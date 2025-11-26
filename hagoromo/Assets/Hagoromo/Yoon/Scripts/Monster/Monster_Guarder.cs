using UnityEngine;

public class Monster_Guarder : MonoBehaviour
{
    Transform target;
    public float ditectDistance = 1.0f; // Distance to detect the player
    bool isDitected = false;
    SpriteRenderer spriteRenderer; // Example, not using if anim added
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (target.position.x - transform.position.x <= ditectDistance)
        {
            if (!isDitected)
            {
                isDitected = true;
                Debug.Log("Player detected!");
                // Add any additional logic here when the player is detected
                Detected(true);
            }
        }
        else
        {
            if (isDitected)
            {
                isDitected = false;
                Detected(false);
            }
        }
    }
    void Detected(bool isDetected)
    {
        // Example action when detected
        if (isDetected)
        {
            spriteRenderer.color = Color.red; // Change color to green when detected
        }
        else
        {
            spriteRenderer.color = Color.white; // Example action when detected
        }
    }
    void Die()
    {
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            Destroy(collision.gameObject); // Destroy the bullet
            if (isDitected)
                return;
            Die();
        }
    }
}
