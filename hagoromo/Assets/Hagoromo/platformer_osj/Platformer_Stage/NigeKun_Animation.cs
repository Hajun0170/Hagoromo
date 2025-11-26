using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class NigeKun_Animation : MonoBehaviour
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
            if (i > anims[state].cells.Count - 1)
            {
                i = 0;
            }
            sr.flipX = (state == 2);
            sr.sprite = anims[state].cells[i];
            yield return new WaitForSeconds(Delay);
        }
    }
    int state = 0;
    public void UpdateState(int state)
    {
        this.state = state; //0-> idle 1-> right_run 2-> left_run
    }
}
