using UnityEngine;
using UnityEngine.Events;

public class Gimmik_End : MonoBehaviour
{
    public UnityEvent onToggle;
    public CameraController cameraController;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            cameraController.GetComponent<CameraController>().UnlockCamera();
            onToggle.Invoke();
        }
    }
}
