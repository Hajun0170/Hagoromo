using UnityEngine;

public class Chest : MonoBehaviour
{
    public bool canOpen = false;
    public void Open()
    {
        if (!canOpen) return;
        gameObject.GetComponent<Collider2D>().enabled = false;
    }
    public void Close()
    {
    }
}
