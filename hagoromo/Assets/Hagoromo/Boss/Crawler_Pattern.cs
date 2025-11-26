using System.Collections;
using UnityEngine;

public class Crawler_Pattern: Mob
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Coroutine());
    }
    int index = 0;
    public void SetIndex(int i) => index = i;
    public GameObject gAtk1, gAtk2, gAtk3, gAtk4, gAtk5,gAtkTimer;
    IEnumerator Coroutine()
    {
        while (true)
        {
            yield return null;
            gAtk1.SetActive(true);
            yield return new WaitForSeconds(3);
            atkable = true;
            gAtkTimer.SetActive(true);
            yield return new WaitForSeconds(2);
            atkable = false;
            gAtk2.SetActive(true);
            gAtkTimer.SetActive(false);
            yield return new WaitUntil(() => index == 1);
            yield return new WaitForSeconds(2);
            gAtk3.SetActive(true);
            yield return new WaitForSeconds(3);
            gAtk4.SetActive(true);
            yield return new WaitUntil(() => index == 2);
            gAtk5.SetActive(true);
            yield return new WaitForSeconds(3);
            if (HP <= 0)
            {
                print("GameClear");
                break;
            }
            yield return new WaitForSeconds(1);
            index = 0;
        }
    }
}
