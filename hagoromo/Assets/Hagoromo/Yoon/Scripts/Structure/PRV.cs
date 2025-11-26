using UnityEngine;
using UnityEngine.Events;

public class PRV : MonoBehaviour
{
    public UnityEvent onPressed;    // 눌렸을 때 실행할 이벤트
    public UnityEvent onReleased;   // 해제됐을 때 실행할 이벤트

    public Sprite pressedSprite;
    Sprite originalSprite;

    bool isPressed;
    public float requiredMass = 1.0f; // 최소 무게
    public float pressedOffsetY = -0.1f; // 눌릴 때 내려가는 offset 값

    Vector2 originalColliderOffset;
    SpriteRenderer spriteRenderer;
    Collider2D col;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        originalSprite = spriteRenderer.sprite;

        if (col is BoxCollider2D)
            originalColliderOffset = ((BoxCollider2D)col).offset;
        else if (col is CircleCollider2D)
            originalColliderOffset = ((CircleCollider2D)col).offset;
        // 필요하면 다른 콜라이더도 추가 가능
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<Rigidbody2D>().mass >= requiredMass)
        {
            if (!isPressed)
            {
                isPressed = true;
                spriteRenderer.sprite = pressedSprite;
                SetColliderOffset(originalColliderOffset + new Vector2(0, pressedOffsetY));
                onPressed.Invoke();
            }
        }
        else
        {
            if (isPressed)
            {
                isPressed = false;
                spriteRenderer.sprite = originalSprite;
                SetColliderOffset(originalColliderOffset);
                onReleased.Invoke();
            }
        }
    }
    private void OnCollisionExit2D(Collision2D other)
    {
        if (isPressed)
        {
            isPressed = false;
            spriteRenderer.sprite = originalSprite;
            SetColliderOffset(originalColliderOffset);
            onReleased.Invoke();
        }
    }

    private void SetColliderOffset(Vector2 offset)
    {
        col.offset = offset;
    }
}
