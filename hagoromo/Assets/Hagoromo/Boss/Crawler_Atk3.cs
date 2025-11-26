using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Crawler_Atk3 : MonoBehaviour
{
    public GameObject gWebShot;

    void Start()
    {
        StartAttack();
    }
    public void StartAttack() => StartCoroutine(Coroutine());

    int count = 6;
    float r = 15;
    IEnumerator Coroutine()
    {
        for (int i = 0; i < count; i++)
        {
            yield return null;
            var obj = Instantiate(gWebShot);
            obj.transform.position = transform.position;
            float rot = (i + 1) / (float)count * Mathf.PI;
            Vector3 dest = new Vector3(Mathf.Cos(rot),-Mathf.Sin(rot), 0) * r;
            obj.LeanMoveLocal(dest, 1)
            .setOnComplete(() => obj.SetActive(false));
            yield return new WaitForSeconds(0.1f);
        }
    }
    
}
