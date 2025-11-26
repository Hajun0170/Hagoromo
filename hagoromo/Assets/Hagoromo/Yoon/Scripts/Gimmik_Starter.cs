using UnityEngine;

public class Gimmik_Starter : Toggle
{
    public Transform cameraZoomedPosition;
    public CameraController cameraController;
    public float zoomedCameraSize = 15f;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            onToggle.Invoke();
            cameraController.GetComponent<CameraController>().LockCamera(cameraZoomedPosition, zoomedCameraSize);
        }
    }
}
