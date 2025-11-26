using System.Collections;
using UnityEngine;

public class Karasu_Pattern : Mob
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Karasu_Animation anim;
    RtmPattern rtmPattern;
    void Start()
    {
        rtmPattern = transform.GetChild(0).GetComponent<RtmPattern>();
        anim = GetComponent<Karasu_Animation>();
    }
    public GameObject wall1, wall2;
    public override void Engage()
    {
        if (index > -1)
        {
            wall1.SetActive(true);
            wall2.SetActive(true);
            StartCoroutine(Coroutine());
            base.Engage();
        }
    }
    // Update is called once per frame
    int index = 0;
    void Defense_Phase()
    {
        index = 0;
        anim.UpdateState(1);
        rtmPattern.GetEnemy();
    }
    public void Defense_Sucd()
    {
        index = 1;
    }
    public void Defense_Fail()
    {
        anim.UpdateState(4);
        MyData.Instance.hp--;
        index = 1;
    }

    public GameObject gAtkTimer;
    IEnumerator Coroutine()
    {
        float my_s = MyData.Instance.goddess;
        float this_s = SCRD;
        rtmPattern.dt=(my_s>this_s)?1:0.5f;
        while (true)
        {
            yield return null;
            anim.UpdateState(0);
            Defense_Phase();
            yield return new WaitUntil(() => index >= 1);
            anim.UpdateState(2);
            atkable = true;
            gAtkTimer.SetActive(true);
            yield return new WaitForSeconds(2);
            atkable = false;
            if (HP <= 0)
            {
                print("GameClear");
                anim.enabled = false;
                anim.UpdateState(3);
                wall1.SetActive(false);
                wall2.SetActive(false);
                index = -1;
                break;
            }
            yield return new WaitForSeconds(1);
        }
    }
}
