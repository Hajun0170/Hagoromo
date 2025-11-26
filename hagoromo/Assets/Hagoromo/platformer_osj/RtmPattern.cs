using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RtmPattern : MonoBehaviour
{
    public Transform tParent;
    public List<int> patterns = new List<int>();//0:up 1:right 2:down 3:left
    int i = -1;
    public void GetEnemy()
    {
        foreach (var item in ptnObjs)
        {
            item.SetActive(false);
        }
        i = -2;
    }

    List<GameObject> ptnObjs = new List<GameObject>();
    void Start()
    {
        for (int i = 0; i < patterns.Count; i++)
        {
            var obj = Instantiate(LabelData.Instance.GetValue("ptn_obj").gobject, tParent);
            obj.transform.position = tParent.position + new Vector3(i, 0, 0);
            ptnObjs.Add(obj);
            obj.SetActive(false);
        }
    }
    float time=0;
    public float dt = 1;
    public UnityEvent sucd_events,fail_events;
    void Update()
    {
        if (patterns.Count == 0) return;
        if (i == -2)
        {
            i = 0;
        }
        for (int j = 0; j < patterns.Count; j++)
        {
            if (i != j) continue;
            int state = 0;//1:활성화,2:침
            float gap = Time.time - time;
            if (i>0&&gap > 2*dt)
            {
                //GameOver
                fail_events.Invoke();
                i = -3;
                foreach (var item in ptnObjs)
                {
                    item.SetActive(false);
                }
                break;
            }
            if (i == 0 || (i > 0 && (gap >= dt && gap <= 2*dt)))
            {
                state = 1;
                ptnObjs[i].SetActive(true);
                bool input = false;
                switch (patterns[i])
                {
                    case 0:input = Input.GetKey(KeyCode.A);break;
                    case 1:input = Input.GetKey(KeyCode.S);break;
                    case 2:input = Input.GetKey(KeyCode.W);break;
                    case 3:input = Input.GetKey(KeyCode.D);break;
                    default: break;
                }
                if (input) state = 2;
            }

            if (state == 1)
            {
                string targetS = null;
                switch (patterns[i])
                {
                    case 0: targetS = "left_unfill"; break;
                    case 1: targetS = "down_unfill"; break;
                    case 2: targetS = "up_unfill"; break;
                    case 3: targetS = "right_unfill"; break;
                    default: break;
                }
                ptnObjs[i].GetComponent<SpriteRenderer>().sprite = LabelData.Instance.GetValue(targetS).sprite;
            }
            
            if (state == 2)
            {
                string targetS = null;
                switch (patterns[i])
                {
                    case 0: targetS = "left_fill"; break;
                    case 1: targetS = "down_fill"; break;
                    case 2: targetS = "up_fill"; break;
                    case 3: targetS = "right_fill"; break;
                    default: break;
                }
                ptnObjs[i].GetComponent<SpriteRenderer>().sprite = LabelData.Instance.GetValue(targetS).sprite;
                if (i == patterns.Count - 1)
                {
                    sucd_events.Invoke();
                    //GameClear
                    i = -3;
                    foreach (var item in ptnObjs)
                    {
                        item.SetActive(false);
                    }
                }
                else
                {
                    //Prepare Next
                    i++;
                    time = Time.time;
                }
            }
        }
    }
}
