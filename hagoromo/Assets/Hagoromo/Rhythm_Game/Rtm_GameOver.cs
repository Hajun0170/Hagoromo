using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMOD.Studio;
public class Rtm_GameOver : MonoBehaviour
{
    [SerializeField] TMPro.TMP_Text tRetry;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Bus masterBus = RuntimeManager.GetBus("bus:/"); 
        masterBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
        
        if (MyData.Instance.redo_coin > 0)
        {
            tRetry.text
            = $"Retry? ({MyData.Instance.redo_coin})";
        }
        else
        {
            tRetry.text
            = $"Restart It";
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            if (MyData.Instance.redo_coin > 0)
            {
                MyData.Instance.redo_coin--;
                MyData.Instance.hp = 10;
                SceneManager.LoadScene("Rtm_UI");
            }
            else
            {
                Save_Reset.DoReset();
                SceneManager.LoadScene(0);
            }
        }
    }
}
