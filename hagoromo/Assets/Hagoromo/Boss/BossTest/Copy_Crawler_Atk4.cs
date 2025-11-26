using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Copy_Crawler_Atk4 : MonoBehaviour
{
    public RtmPattern pattern;

    public GameObject kiba1, kiba2;
    void Start()
    {
        kiba1.SetActive(true);
        kiba2.SetActive(true);
        pattern.GetEnemy();
    }

    public void Sucd()
    {
        kiba1.SetActive(false);
        kiba2.SetActive(false);
    }

    public void Fail()
    {
        kiba1.LeanMoveY(3, 0.2f)
        .setOnComplete(() => kiba1.SetActive(false));
        
        kiba2.LeanMoveY(3, 0.2f)
        .setOnComplete(() => kiba2.SetActive(false));
    }
}
