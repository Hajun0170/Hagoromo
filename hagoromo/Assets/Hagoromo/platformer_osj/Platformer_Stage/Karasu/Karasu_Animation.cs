using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Karasu_Animation : MonoBehaviour
{
    SpriteRenderer sr;
    private void Start()
    {
        tPlayer = GameObject.FindWithTag("Player").transform;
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
                if (state == 3) break;
                i = 0;
            }
            sr.sprite = anims[state].cells[i];
            yield return new WaitForSeconds(Delay);
        }
    }
    Transform tPlayer;
    void Update()
    {
        bool isLeft = (tPlayer.position.x < transform.position.x);
        sr.flipX = isLeft;
    }
    int state = 0;
    public void UpdateState(int state)
    {
        this.state = state; //0-> idle 1-> atk 2->def
    }
}
