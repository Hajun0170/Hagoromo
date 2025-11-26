using UnityEngine;
using UnityEngine.Events;

public class RtmBridge_Destination : MonoBehaviour
{
    public UnityEvent events;
    public string targetName;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == targetName)
            events.Invoke();
    }
}
