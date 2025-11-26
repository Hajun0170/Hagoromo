using UnityEngine;

public class Dummy : MonoBehaviour
{
    Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            animator.SetTrigger("Hit");
            Destroy(collision.gameObject);
        }
    }
}
