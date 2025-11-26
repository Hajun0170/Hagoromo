using UnityEngine;

public class CameraPoint : MonoBehaviour
{
     private CameraZoom camZoom;

    public bool zoomOutOnEnter = true;  // true면 들어올 때 ZoomOut, false면 ZoomIn
    public bool zoomInOnExit = true;    // true면 나갈 때 ZoomIn

    void Start()
    {
        camZoom = Camera.main.GetComponent<CameraZoom>();
        if (camZoom == null)
            Debug.LogWarning("CameraZoom 스크립트를 메인 카메라에서 찾을 수 없습니다.");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && camZoom != null)
        {
            if (zoomOutOnEnter)
                camZoom.ZoomOut();
            else
                camZoom.ZoomIn();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && camZoom != null)
        {
            if (zoomInOnExit)
                camZoom.ZoomIn();
        }
    }
}