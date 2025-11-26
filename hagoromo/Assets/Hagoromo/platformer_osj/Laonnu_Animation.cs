using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laonnu_Animation : MonoBehaviour
{
    SpriteRenderer sr;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(State());
    }
    public List<AnimationSet> anims = new List<AnimationSet>();
    [SerializeField] float Delay = 0.1f;
    IEnumerator State()
    {
        yield return null;
        int i = 0;
        while (true)
        {
            i++;
            if (i > anims[0].cells.Count - 1)
            {
                i = 0;
            }
            sr.sprite = anims[0].cells[i];
            yield return new WaitForSeconds(Delay);
        }
    }
}
