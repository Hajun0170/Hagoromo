using System.Collections;
using UnityEngine;

public class LevelSwitch_1_Gimic : MonoBehaviour
{
    public GameObject g1, g2, g3, g4;
    bool inCoroutine = false;
    public void StartGimic()
    {
        if(!inCoroutine)
        StartCoroutine(Gimic_Coroutine());
    }
    void Start()
    {
        isGetJSS = Map2Save.Instance.god1;
    }
    bool isGetJSS = false;
    public void GetJSS() => isGetJSS = true;
    IEnumerator Gimic_Coroutine()
    {
        inCoroutine = true;

        g1.SetActive(true);
        yield return new WaitForSeconds(1);
        g1.SetActive(false);
        g2.SetActive(true);
        yield return new WaitForSeconds(1);
        g2.SetActive(false);
        g3.SetActive(true);
        g4.SetActive(!isGetJSS);
        yield return new WaitForSeconds(2);
        g3.SetActive(false);
        g4.SetActive(false);

        inCoroutine = false;
    }
}
