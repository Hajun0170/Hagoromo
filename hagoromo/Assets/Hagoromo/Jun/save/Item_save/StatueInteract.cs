using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class StatueInteract : MonoBehaviour
{
    public int index;                // 0~2
    public Map3_Stage_Manager manager;
    public KeyCode key = KeyCode.E;
    bool inside = false;

    void OnTriggerEnter2D(Collider2D other){ if (other.CompareTag("Player")) inside = true; }
    void OnTriggerExit2D(Collider2D other) { if (other.CompareTag("Player")) inside = false; }

    void Update()
    {
        if (inside && Input.GetKeyDown(key) && manager)
            manager.UseStatue(index);
    }
}
