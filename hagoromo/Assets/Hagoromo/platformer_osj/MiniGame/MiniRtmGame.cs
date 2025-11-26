using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;
using FMODUnity;
using FMOD.Studio;
public class MiniRtmGame : MonoBehaviour
{
    public EventReference bgm_event;
    EventInstance bgm_instance;
    public MusicData musicData;//임시
    public GameObject pNote;//노트 프리팹

    void OnEnable()
    {
        Halt();
        StartCoroutine(InMusic(musicData));
    }
    void Halt()
    {
        var player_Move = FindFirstObjectByType<Player_Move>();
        var player_Command = FindFirstObjectByType<Player_Command>();
        player_Move.enabled = false;
        player_Command.enabled = false;
    }
    //선입선출
    public List<NoteData> note0 = new List<NoteData>();
    public List<NoteData> note1 = new List<NoteData>();
    public List<NoteData> note2 = new List<NoteData>();
    public List<NoteData> note3 = new List<NoteData>();

    double EndTime = 0;
    void StartBGM() => bgm_instance.start();
    IEnumerator InMusic(MusicData data)
    {
        print("InMusic");
        score_board.text = "";
        combo_board.text = "";
        combo_cnt = 0;
        perfect_cnt = 0;
        normal_cnt = 0;
        score = 0;

        bgm_instance = RuntimeManager.CreateInstance(bgm_event);
        bgm_instance.setVolume(0.8f);

        yield return null;
        EndTime = data.notes[data.notes.Length - 1].endTime + 1;
        List<Transform> obj_pool = new List<Transform>();
        for (int j = 0; j < data.notes.Length; j++)
        {
            var obj = Instantiate(pNote);
            obj.SetActive(false);
            obj_pool.Add(obj.transform);
        }

        double time = Time.timeAsDouble;

        double gloablStartTime = NoteLanding * 2;
        Invoke("StartBGM", (float)gloablStartTime);

        int i = 0;
        while (true)
        {
            if (i > data.notes.Length - 1) break;
            var note = data.notes[i];
            var tnote = obj_pool[i];

            if (note.active == false)
            {
                //active가 아닐시 넘어가기
                i++;
                continue;
            }
            else
            {
                yield return new WaitUntil(() =>
                Time.timeAsDouble - time >= note.startTime + NoteLanding
                );
            }
            i++;
            tnote.gameObject.SetActive(true);
            tnote.SetParent(transform);
            tnote.localPosition = new Vector3(-7.2f + note.position, 5, 10);

            SpriteRenderer sr = tnote.GetComponent<SpriteRenderer>();
            switch (note.position)
            {
                case 0:
                    sr.sprite = LabelData.Instance.GetValue("left_fill").sprite;
                    note0.Add(note);
                    break;
                case 1:
                    sr.sprite = LabelData.Instance.GetValue("down_fill").sprite;
                    note1.Add(note);
                    break;
                case 2:
                    sr.sprite = LabelData.Instance.GetValue("up_fill").sprite;
                    note2.Add(note);
                    break;
                case 3:
                    sr.sprite = LabelData.Instance.GetValue("right_fill").sprite;
                    note3.Add(note);
                    break;
            }
            double length = (note.endTime - note.startTime);
            note.number = i;
            note.gone_judge = false;
            StartCoroutine(NoteApply(tnote, length, i, note.position));
        }
        //리겜 종료
        yield return new WaitUntil(() => Time.timeAsDouble - time >= EndTime + gloablStartTime);
        float ideal_accuracy = data.notes.Length;
        float my_accuracy = perfect_cnt + normal_cnt * 0.8f;
        t = (my_accuracy) / ideal_accuracy;
        gRewarder.SetActive(true);
        gameObject.SetActive(false);
    }
    public float t;
    [SerializeField] GameObject gRewarder;
    int combo_cnt = 0;
    int perfect_cnt = 0;
    int normal_cnt = 0;
    public int score = 0;
    float PerfectRatio = 0.1f;
    float NoteLanding = 1;

    float CorrectionRadius = 0.1f;
    IEnumerator NoteApply(Transform Note, double Length, int number, int position)//number-> 생성시 할당되는 고유숫자
    {
        Note.LeanMoveLocalY(-13, NoteLanding*2);
        double time = Time.timeAsDouble;

        bool isJudged = false;
        int judge = -1;//miss,normal,perfect

        double gap;
        while (true)
        {
            yield return null;
            gap = Time.timeAsDouble - time;
            if (gap > Length + NoteLanding) break;

            if (gap >= NoteLanding/2)
            {
                switch (position)
                {
                    case 0:
                        if (note0.Count > 0)
                        {
                            if (note0[0].number == number)
                            {
                                isJudged = i1;
                            }
                        }
                        break;
                    case 1:
                        if (note1.Count > 0)
                        {
                            if (note1[0].number == number)
                            {
                                isJudged = i2;
                            }
                        }
                        break;
                    case 2:
                        if (note2.Count > 0)
                        {
                            if (note2[0].number == number)
                            {
                                isJudged = i3;
                            }
                        }
                        break;
                    case 3:
                        if (note3.Count > 0)
                        {
                            if (note3[0].number == number)
                            {
                                isJudged = i4;
                            }
                        }
                        break;
                }
            }
                //gap judge
                if (isJudged)
                {

                    if (gap > NoteLanding)
                    {
                        if ((gap - NoteLanding - CorrectionRadius) <= Length * PerfectRatio) judge = 1;//10%
                        else judge = 0;
                    }
                    else if (gap - NoteLanding + CorrectionRadius >= 0)
                    {
                        judge = 0;
                    }
                    //나머지는 미스
                    break;
                }
            

        }
        //판정
        JudgeEffect.Instance.DoEffect(judge);
        if (judge > -1)
        {
            float score_add = 100*((float)Length-Mathf.Abs((float)gap - NoteLanding))/((float)Length);//보너스 가산 있어야함
            score += (int)score_add;
            combo_cnt++;
            Note.gameObject.SetActive(false);
            if (judge == 1) bgm_instance.setVolume(1);
            else bgm_instance.setVolume(0.8f);
        }
        else
        {
            bgm_instance.setVolume(0.5f);
            combo_cnt = 0;
        }
        if (judge == 0) normal_cnt++;
        else if (judge == 1) perfect_cnt++;
        float precision = (normal_cnt*0.8f + perfect_cnt) / ((float)(number+1))*100;
        precision = ((int)precision * 10) / 10.0f;

        score_board.text = $"{precision}%";
        combo_board.text = (combo_cnt >= 5) ? $"{combo_cnt} COMBO!" : "";
        //제거
        switch (position)
        {
            case 0:
                note0.RemoveAt(0);
                break;
            case 1:
                note1.RemoveAt(0);
                break;
            case 2:
                note2.RemoveAt(0);
                break;
            case 3:
                note3.RemoveAt(0);
                break;
        }
    }
    [SerializeField] TMPro.TMP_Text score_board,combo_board;
    // Update is called once per frame
    bool i1, i2, i3, i4;
    public GameObject l1, l2, l3, l4;

    float timer1, timer2, timer3, timer4;

    float time_limit = 0.5f;
    void Update()
    {
        //Input 처리
        if (Input.GetKey(KeyCode.A))
        {
            timer1 += Time.deltaTime;
            if (timer1 >= time_limit)
            {
                timer1 = time_limit;
                i1 = false;
            }
            else
            {
                i1 = true;
            }
        }
        else
        {
            timer1 = 0;
            i1 = false;
        }

        if (Input.GetKey(KeyCode.S))
        {
            timer2 += Time.deltaTime;
            if (timer2 >= time_limit)
            {
                timer2 = time_limit;
                i2 = false;
            }
            else
            {
                i2 = true;
            }
        }
        else
        {
            timer2 = 0;
            i2 = false;
        }

        if (Input.GetKey(KeyCode.W))
        {
            timer3 += Time.deltaTime;
            if (timer3 >= time_limit)
            {
                timer3 = time_limit;
                i3 = false;
            }
            else
            {
                i3 = true;
            }
        }
        else
        {
            timer3 = 0;
            i3 = false;
        }

        
        if (Input.GetKey(KeyCode.D))
        {
            timer4 += Time.deltaTime;
            if (timer4 >= time_limit)
            {
                timer4 = time_limit;
                i4 = false;
            }
            else
            {
                i4 = true;
            }
        }
        else
        {
            timer4 = 0;
            i4 = false;
        }

        l1.SetActive(i1);
        l2.SetActive(i2);
        l3.SetActive(i3);
        l4.SetActive(i4);
    }
}
