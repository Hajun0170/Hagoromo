using UnityEngine;

public class Bringable_Torch : MonoBehaviour
{
    public Transform playerHoldPosition; // 플레이어가 토치를 들 위치
    private bool isPlayerInRange = false;
    private bool isHeld = false;
    private Transform originalParent;
    private Rigidbody2D rb;

    void Start()
    {
        originalParent = transform.parent;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.S))
        {
            if (!isHeld)
            {
                // 집기
                isHeld = true;
                transform.SetParent(playerHoldPosition);
                transform.localPosition = Vector3.zero;
                rb.isKinematic = true;
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}
