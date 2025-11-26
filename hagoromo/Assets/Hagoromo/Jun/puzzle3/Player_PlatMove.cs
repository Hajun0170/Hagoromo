using UnityEngine;

public class Player_PlatMove : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform platformTransform = null;
    private Vector3 lastPlatformPos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (platformTransform != null)
        {
            Vector3 platformDelta = platformTransform.position - lastPlatformPos;
            transform.position += platformDelta;
            lastPlatformPos = platformTransform.position;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            platformTransform = collision.transform;
            lastPlatformPos = platformTransform.position;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            if (collision.transform == platformTransform)
                platformTransform = null;
        }
    }
}
