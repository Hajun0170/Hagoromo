using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player_Animation : MonoBehaviour
{
    SpriteRenderer sr;
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(State());
    }
    public List<AnimationSet> anims = new List<AnimationSet>();
    [SerializeField] float Delay = 0.1f;

    int state = 0, state_prev = 0;
    IEnumerator State()
    {
        yield return null;
        int i = 0;
        while (true)
        {
            if (state != 5&&state != 6&&state != 7)
            {
                if (dir_y == 0)
                {
                    if (dir_x == 0)
                    {
                        state = 0;//idle
                    }
                    else if (dir_x == -1)
                    {
                        state = 1;//left walk
                        sr.flipX = true;
                    }
                    else
                    {
                        state = 2;//right walk
                        sr.flipX = false;
                    }
                }
                else
                {
                    if (dir_y == 1) state = 3;//jump
                    if (dir_y == -1) state = 4;//crouch
                }
            }

            if (state_prev != state)
            {
                state_prev = state;
                i = 0;
            }
            else
            {
                i++;
                if (i > anims[state].cells.Count - 1)
                {
                    if (state == 5||state==7) state = 0;

                    if (state != 6) i = 0;
                    else
                    {
                        i = anims[state].cells.Count - 1;
                    }
                }
            }
            sr.sprite = anims[state].cells[i];
            yield return new WaitForSecondsRealtime(Delay);
        }
    }
    int dir_x = 0, dir_y = 0;
    public void UpdateState(int dir_x, int dir_y)
    {
        this.dir_x = dir_x;
        this.dir_y = dir_y;
    }

    public void UpdateState(int state)
    {
        this.state = state;
    }
}

[System.Serializable]
public class AnimationSet
{
    public List<Sprite> cells = new List<Sprite>();
    public string label;
}