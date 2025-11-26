using UnityEngine;

public class RangeAttack : MonoBehaviour
{
    public float direction_x;
    public float speed;
    void Update()
    {
        // Move the projectile in the specified direction
        transform.Translate(Vector2.right * direction_x * speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
            return;
        }
    }
}
