using UnityEngine;

public class Sequance_Trigger : Toggle
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        onToggle.Invoke();
        Destroy(gameObject);
    }
}
