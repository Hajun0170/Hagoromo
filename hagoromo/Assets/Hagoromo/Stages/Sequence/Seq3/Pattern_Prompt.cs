using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class Pattern_Prompt : MonoBehaviour
{
    public List<GameObject> prompts = new List<GameObject>();

    void Start() => StartCoroutine(Coroutine());
    IEnumerator Coroutine()
    {
        while (true)
        {
            foreach (var item in prompts)
            {
                item.SetActive(false);
            }
            yield return new WaitForSeconds(0.5f);
            foreach (var item in prompts)
            {
                item.SetActive(true);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}
