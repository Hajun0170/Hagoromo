using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Crawler_Atk1 : MonoBehaviour
{
    //아래에서 손나옴
    public GameObject range, claw, bridge;

    void Start()
    {
        StartAttack();
    }
    public void StartAttack() => StartCoroutine(Coroutine());

    IEnumerator Coroutine()
    {
        range.SetActive(true);
        claw.SetActive(true);
        bridge.SetActive(true);
        yield return new WaitForSeconds(1);
        claw.LeanMoveX(-12, 1)
        .setOnComplete(() =>
        {
            
            bridge.SetActive(false);
            claw.LeanMoveX(12, 1)
            .setOnComplete(() =>
            {
                claw.SetActive(false);
                range.SetActive(false);
            });
        });
    }
    
}
