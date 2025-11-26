using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class RtmUI_Manager : MonoBehaviour
{
    Mode mode = 0;
    int index = 1;

    public Transform[] tBtns = new Transform[3];
    public Transform tPointer;
    [SerializeField] TMPro.TMP_Text board;
    void Start()
    {
        board.text =
        $"SACRED : {MyData.Instance.goddess}({(int)(Grader.ScoreBonus(MyData.Instance.goddess/16.0f)*100)}%)<br>HP : {MyData.Instance.hp}";
        if (MyData.Instance.evidence < 3)
        {
            tBtns[0].GetComponent<UnityEngine.UI.Image>().color = Color.gray;
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            index--;
            if (index < 0) index = 0;
            if (index == 0 && MyData.Instance.evidence < 3) index = 1;
            mode = (Mode)index;
            tPointer.LeanMoveY(tBtns[index].transform.position.y, 0.1f);
            MyData.Instance.mode = index;
            MyData_Saver.Save();
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            index++;
            if (index > 2) index = 2;
            mode = (Mode)index;
            tPointer.LeanMoveY(tBtns[index].transform.position.y, 0.1f);
            MyData.Instance.mode = index;
            MyData_Saver.Save();
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            SceneManager.LoadScene("rtm_game_1");
        }
    }
}

public enum Mode{normal,hard,expert}