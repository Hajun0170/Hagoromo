using System.Collections;
using UnityEngine;

public class ChartSetter : MonoBehaviour
{
    [SerializeField] NoteManager noteManager;
    void Start()
    {
        noteManager.enabled = false;
        var chart = Resources.Load<MusicData>("Music/Chart/piano_2_chart_hard");
        if (MyData.Instance.mode == 0)
        {
            chart = Resources.Load<MusicData>("Music/Chart/piano_2_chart_easy");
        }
        else if (MyData.Instance.mode == 2)
        {
            chart = Resources.Load<MusicData>("Music/Chart/piano_2_chart_expert");
        }
        noteManager.musicData = chart;
        gPanel1.transform.GetChild(0).GetComponent<TMPro.TMP_Text>().text
        = $"BONUS : {(int)(Grader.ScoreBonus(MyData.Instance.goddess/14.0f)*100)}%";

        string mode = "HARD";
        if (MyData.Instance.mode == 0) mode = "EASY";
        else if (MyData.Instance.mode == 2) mode = "EXPERT";
        gPanel2.transform.GetChild(0).GetComponent<TMPro.TMP_Text>().text
        =mode;
        StartCoroutine(Coroutine());
    }
    [SerializeField] GameObject gPanel1, gPanel2;
    IEnumerator Coroutine()
    {
        yield return null;
        gPanel1.SetActive(true);
        yield return new WaitForSeconds(2);
        gPanel1.SetActive(false);
        gPanel2.SetActive(true);
        yield return new WaitForSeconds(2);
        gPanel2.SetActive(false);
        yield return new WaitForSeconds(1);
        noteManager.enabled = true;
    }

}
