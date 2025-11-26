using UnityEngine;

public class Rythm_Bar : MonoBehaviour
{
    public bool isPlaying = false;
    public float speed;
    public bool isInRange = false;
    void Update()
    {
        if (!isPlaying) return;
        gameObject.transform.Translate(Vector3.right * speed * Time.deltaTime);
        if (isInRange)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                // Hit logic
                Debug.Log("Hit!");
            }
        }
        else
        {
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hit Image"))
        {
            isInRange = true;
        }
        else
        {
            speed *= -1f;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Hit Image"))
        {
            isInRange = false;
        }
    }
}
