using UnityEngine;
using System.Collections.Generic;

public class Monster_Anim : MonoBehaviour
{
    Animator animator;
    SpriteRenderer spriteRenderer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }
    public void PlayIdle()
    {
        spriteRenderer.flipX = true;
    }
    public void PlayLeft()
    {
        spriteRenderer.flipX = true;
        animator.SetTrigger("Right");
    }
    public void PlayRight()
    {
        spriteRenderer.flipX = false;
        animator.SetTrigger("Right");
    }
    public void PlayUp()
    {
        spriteRenderer.flipX = true;
        animator.SetTrigger("Up");
    }
    public void PlayDown()
    {
        spriteRenderer.flipX = true;
        animator.SetTrigger("Down");
    }
    public void PlayDie()
    {
        animator.SetTrigger("Die");
    }
    public void Die()
    {
        gameObject.SetActive(false);
    }
}