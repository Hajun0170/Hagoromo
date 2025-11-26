using System.Collections;
using UnityEngine;

public class Ssen_Mob : MonoBehaviour
{
    public void Init()
    {
        StartCoroutine(Coroutine());
    }
    int index = 0;
    public void Defend_Sucd(int i) => index = i;
    public void Defend_Fail(int i)
    {
        index = i;
        MyData.Instance.hp -= 1;
        if (MyData.Instance.hp <= 0)
        {
            //gameOver
        }
    }
    public void Atk_Sucd()
    {
        //Game Clear
        print("Game Clear");
        StopAllCoroutines();
    }

    public void Atk_Fail()
    {
        //Game Redo
        print("Redo");
        index = -1;
    }
    public RtmPattern p1, p2, p3;
    IEnumerator Coroutine()
    {
        while (true)
        {
            yield return null;
            index = 0;
            p1.GetEnemy();//defense1
            yield return new WaitUntil(() => index >= 1);
            p2.GetEnemy();//defense2
            yield return new WaitUntil(() => index >= 2);
            p3.GetEnemy();//atk
            yield return new WaitUntil(() => index ==-1);
        }
    }
}
