using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
public class NoteManager : MonoBehaviour
{
    public EventReference bgm_event;
    EventInstance bgm_instance;
    public MusicData musicData;//임시
    public GameObject pNote;//노트 프리팹

    void Start()
    {
        bonus = Grader.ScoreBonus(MyData.Instance.goddess/14.0f);
        hp_board.text = $"HP : {MyData.Instance.hp}";
        StartCoroutine(InMusic(musicData));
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
            tnote.position = new Vector3(-2.25f + (1.5f) * note.position, 4, 10);

            SpriteRenderer sr = tnote.GetComponent<SpriteRenderer>();
            switch (note.position)
            {
                case 0:
                    ne0.DoEffect();
                    sr.sprite = LabelData.Instance.GetValue("left_fill").sprite;
                    note0.Add(note);
                    break;
                case 1:
                    ne1.DoEffect();
                    sr.sprite = LabelData.Instance.GetValue("down_fill").sprite;
                    note1.Add(note);
                    break;
                case 2:
                    ne2.DoEffect();
                    sr.sprite = LabelData.Instance.GetValue("up_fill").sprite;
                    note2.Add(note);
                    break;
                case 3:
                    ne3.DoEffect();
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
        end_event.Invoke();
    }
    public void GoRtm2()
    {
        var obj = GetComponent<ToRtm2>();
        obj.Go();
    }
    public void GameEnding()
    {
        MyData.Instance.score = score;
        float ideal_accuracy = musicData.notes.Length * 2;
        int my_accuracy = perfect_cnt * 2 + normal_cnt;
        float accuracy = (my_accuracy) / ideal_accuracy * 100;
        accuracy = ((int)accuracy * 10) / 10.0f;
        MyData.Instance.precision = accuracy;
        MyData.Instance.combo = combo_cnt;
        MyData_Saver.Save();
        SceneManager.LoadScene("Seq9_2");
    }
    public UnityEvent end_event;
    [SerializeField] NoteEffect ne0, ne1, ne2, ne3;
    int combo_cnt = 0;
    int perfect_cnt = 0;
    int normal_cnt = 0;
    int score = 0;
    float bonus = 1;

    float PerfectRatio = 0.1f;
    float NoteLanding = 0.5f;

    float CorrectionRadius = 0.1f;
    IEnumerator NoteApply(Transform Note, double Length, int number, int position)//number-> 생성시 할당되는 고유숫자
    {
        Note.LeanMoveY(-12, NoteLanding*2);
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
            float score_add = 100*((float)Length-Mathf.Abs((float)gap - NoteLanding))/((float)Length)*bonus;//보너스 가산 있어야함
            score += (int)score_add;
            combo_cnt++;
            Note.gameObject.SetActive(false);
            if (judge == 1) bgm_instance.setVolume(1);
            else bgm_instance.setVolume(0.8f);
        }
        else
        {
            MyData.Instance.hp--;
            if (MyData.Instance.hp <= 0)
            {
                SceneManager.LoadScene("Rtm_GameOver");
            }
            hp_board.text = $"HP : {MyData.Instance.hp}";
            bgm_instance.setVolume(0.5f);
            combo_cnt = 0;
        }
        if (judge == 0) normal_cnt++;
        else if (judge == 1) perfect_cnt++;
        float precision = (normal_cnt + perfect_cnt * 1.5f) / ((float)(number+1))*100;
        precision = ((int)precision * 10) / 10.0f;

        score_board.text = $"SCORE<br>{score}<br><br>{precision}%";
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
    [SerializeField] TMPro.TMP_Text score_board,combo_board,hp_board;
    // Update is called once per frame
    bool i1, i2, i3, i4;
    public SpriteRenderer s1, s2, s3, s4;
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


        s1.color = (i1) ? Color.black : Color.white;
        s2.color = (i2) ? Color.black : Color.white;
        s3.color = (i3) ? Color.black : Color.white;
        s4.color = (i4) ? Color.black : Color.white;

        l1.SetActive(i1);
        l2.SetActive(i2);
        l3.SetActive(i3);
        l4.SetActive(i4);
    }
}
