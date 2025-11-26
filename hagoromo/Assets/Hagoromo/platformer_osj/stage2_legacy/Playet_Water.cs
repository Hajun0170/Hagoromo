using UnityEngine;

public class Player_Water : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    Rigidbody2D rb;
    // Update is called once per frame
    void Update()
    {
        bool inWater = Physics2D.Raycast(transform.position, Vector2.up, 1f, (1 << LayerMask.NameToLayer("Water")));
        rb.gravityScale = (inWater) ? 0.01f : 1;
        if (inWater) print("InWater");
    }
}
