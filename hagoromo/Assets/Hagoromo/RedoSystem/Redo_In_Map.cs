using UnityEngine;
using UnityEngine.SceneManagement;
using FMOD.Studio;
using FMODUnity;
public class Redo_In_Map : MonoBehaviour
{
    [SerializeField] GameObject gPanel1, gPanel2;
    [SerializeField] TMPro.TMP_Text board;
    public int mode = 0;
    public void Die()
    {
        Time.timeScale = 0;
        if (MyData.Instance.redo_coin > 0)
        {
            board.text = $"YOU DIED<br><size=100>Redo?({MyData.Instance.redo_coin})</size>";
            gPanel1.SetActive(true);
            //부활
        }
        else
        {
            gPanel2.SetActive(false);
            //초기화
        }
    }
    bool popUp;

    [SerializeField] Transform[] btns = new Transform[2];
    [SerializeField] Transform pointer;
    void Update()
    {
        if (MyData.Instance.hp <= 0 && !popUp)
        {
            Bus masterBus = RuntimeManager.GetBus("bus:/"); 
            masterBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
            popUp = true;
            Die();
        }

        if (popUp)
        {
            if (gPanel1.activeSelf)
            {
                if (Input.GetKeyDown(KeyCode.A))
                {
                    mode = 0;
                    pointer.LeanMoveX(btns[0].position.x, 0.1f)
                    .setIgnoreTimeScale(true);
                }
                if (Input.GetKeyDown(KeyCode.D))
                {
                    mode = 1;
                    pointer.LeanMoveX(btns[1].position.x, 0.1f)
                    .setIgnoreTimeScale(true);
                }
            }
            if (Input.GetKeyDown(KeyCode.S))
            {
                //재도전 혹은 초기화
                if (gPanel1.activeSelf)
                {
                    if (mode == 0)
                    {
                        popUp = false;
                        Time.timeScale = 1;
                        //redo
                        if (player_Revive == null) player_Revive = FindFirstObjectByType<Player_Revive>();
                        player_Revive.Revive();
                        MyData.Instance.hp = 10;
                        MyData.Instance.redo_coin--;
                        gPanel1.SetActive(false);
                    }
                    else
                    {
                        Save_Reset.DoReset();
                        SceneManager.LoadScene(0);
                    }
                }
                else
                {
                    
                    Save_Reset.DoReset();
                    SceneManager.LoadScene(0);
                }
            }
        }
    }
    Player_Revive player_Revive;
}
