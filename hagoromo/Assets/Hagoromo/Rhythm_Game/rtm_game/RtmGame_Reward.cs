using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class RtmGame_Reward : MonoBehaviour
{
    //0,276.1
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] RectTransform info, sirusi;
    [SerializeField] TMPro.TMP_Text board, kanji, eng, tPercent;
    [SerializeField] UnityEngine.UI.Image circle;

    [SerializeField] Light2D gloabl_light;
    void Start()
    {
        int note_cnt = 89;
        string mode = "EASY";
        if (MyData.Instance.mode == 1)
        {
            mode = "HARD";
            note_cnt = 189;
        }
        else if (MyData.Instance.mode == 2)
        {
            mode = "EXPERT";
            note_cnt = 340;
        }
        board.text =
        $"{mode}<br>{MyData.Instance.score} ({MyData.Instance.precision}%)<br>{MyData.Instance.combo} COMBO";
        //리워드 퍼센트 계산
        float baseScore = note_cnt * 90;
        float percent = MyData.Instance.score / baseScore * 100;
        percent = (int)percent;
        if (percent > 100) percent = 100;
        circle.fillAmount = percent / 100.0f;
        reward_feather = (int)(Grader.RewardGrade(percent/100.0f) * 20);
        tPercent.text = $"{reward_feather}";

        info.LeanMoveX(-276.1f, 0.3f);
        sirusi.LeanMoveY(0, 0.5f);
        LeanTween.value(0, 1, 0.5f)
        .setOnUpdate((float t) => gloabl_light.intensity = t);

        StartCoroutine(SeqCoroutine());
    }
    int reward_feather;
    int i = 0;

    float time_limit = 0.5f;
    float time = 0;
    void Update()
    {
        if (time > 0) time -= Time.unscaledDeltaTime;
        if (time < 0) time = 0;
        if (Input.GetKeyDown(KeyCode.S) && time <= 0 && goNext)
        {
            i++;
            time = time_limit;
        }
    }

    public GameObject gMe, gLaon;

    bool goNext = true;

    IEnumerator SeqCoroutine()
    {
        yield return null;

        yield return new WaitUntil(() => i == 1);
        MyData.Instance.feather += reward_feather;
        info.LeanMoveX(-2040, 0.1f)
        .setOnComplete(() => info.gameObject.SetActive(false));
        sirusi.LeanMoveY(900, 0.2f)
        .setOnComplete(() => sirusi.gameObject.SetActive(false));
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up,
        "We did it.", "laonnu");
        yield return new WaitUntil(() => i == 2);
        SceneManager.LoadScene("Seq10");
    }
}
