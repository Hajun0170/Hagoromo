using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RtmPattern_Frog : MonoBehaviour
{
    [SerializeField] Monster_Anim monsterAnim;
    public UnityEvent success_events;
    public UnityEvent fail_events;
    public Transform tParent;
    public List<RythmNote> patterns = new List<RythmNote>();

    List<GameObject> ptnObjs = new List<GameObject>();
    List<string> patternKeys = new List<string> { "up_unfill", "right_unfill", "down_unfill", "left_unfill" };
    public int patternCount;
    public int patternNoteCount = 3;
    float minTimeRange = 0.8f;
    float maxTimeRange = 3f;
    float perfectTime = 0.3f;
    float goodTime = 0.6f;
    void Start()
    {
        for (int i = 0; i < patternNoteCount; i++)
        {
            var obj = Instantiate(LabelData.Instance.GetValue("ptn_obj").gobject, tParent);
            obj.transform.position = tParent.position + new Vector3(i, 0, 0);
            ptnObjs.Add(obj);
            obj.SetActive(false);
        }
    }

    IEnumerator StartRtmPattern()
    {
        yield return new WaitForSeconds(1f);

        for (int i = 0; i < patterns.Count; i++)
        {
            var key = patternKeys[patterns[i].pattern];
            ptnObjs[i].GetComponent<SpriteRenderer>().sprite = LabelData.Instance.GetValue(key).sprite;
            ptnObjs[i].SetActive(true);

            switch (patterns[i].pattern)
            {
                case 0: monsterAnim.PlayUp(); break;
                case 1: monsterAnim.PlayRight(); break;
                case 2: monsterAnim.PlayDown(); break;
                case 3: monsterAnim.PlayLeft(); break;
            }

            Debug.Log($"Pattern {i}: {key} for {patterns[i].time} seconds");
            yield return new WaitForSeconds(patterns[i].time);
        }

        foreach (var obj in ptnObjs)
            obj.SetActive(false);

        KeyCode firstKey = GetKeyCodeFromPattern(patterns[0].pattern);
        bool firstInputCorrect = false;

        while (!firstInputCorrect)
        {
            if (Input.anyKeyDown)
            {
                if (Input.GetKeyDown(firstKey))
                {
                    firstInputCorrect = true;
                    Debug.Log("[Start] First note correct");
                    yield return new WaitForSeconds(0.05f); // prevent double trigger in same frame
                    break;
                }
            }
            yield return null;
        }

        
        for (int i = 1; i < patterns.Count; i++)
        {
            float baseTime = Time.time;
            float targetTime = baseTime + patterns[i-1].time;
            bool judged = false;

            while (Time.time < targetTime + goodTime)
            {
                if (Input.anyKeyDown)
                {
                    KeyCode correctKey = GetKeyCodeFromPattern(patterns[i].pattern);

                    if (Input.GetKeyDown(correctKey))
                    {
                        float offset = Mathf.Abs(Time.time - targetTime);

                        if (offset <= perfectTime)
                        {
                            Debug.Log($"{offset} [Perfect] {i}th input");
                            judged = true;
                        }
                        else if (offset <= goodTime)
                        {
                            Debug.Log($"{offset} [Good] {i}th input");
                            judged = true;
                        }
                        else
                        {
                            Debug.Log($"{offset} [Late] {i}th input");
                        }
                        yield return new WaitForSeconds(0.05f); // prevent double trigger
                        break;
                    }
                    else
                    {
                        Debug.Log($"[Wrong Key] {i}th input");
                        yield return new WaitForSeconds(0.05f); // prevent double trigger
                    }
                }
                yield return null;
            }

            if (!judged)
            {
                Debug.Log("Failed");
                patternCount++;
                fail_events.Invoke();
            }
        }

        Debug.Log("Rhythm pattern complete");
        StartRtm();
    }

    public void StartRtm()
    {
        if (patternCount <= 0)
        {
            success_events.Invoke();
            return;
        }
        patternCount--;
        patterns.Clear();
        for (int i = 0; i < patternNoteCount; i++)
        {
            patterns.Add(new RythmNote(Random.Range(0, 4), Random.Range(minTimeRange, maxTimeRange)));
        }
        StartCoroutine(StartRtmPattern());
    }

    KeyCode GetKeyCodeFromPattern(int pattern)
    {
        return pattern switch
        {
            0 => KeyCode.W,
            1 => KeyCode.D,
            2 => KeyCode.S,
            3 => KeyCode.A,
            _ => KeyCode.None
        };
    }

    public class RythmNote
    {
        public int pattern;
        public float time;
        public RythmNote(int pattern, float time)
        {
            this.pattern = pattern;
            this.time = time;
        }
    }
}
