using UnityEngine;
using System.Collections;

public class CameraZoom : MonoBehaviour
{
    private Camera cam;
    private float defaultSize;
    public float zoomedOutSize = 10f;
    public float zoomSpeed = 2f;

    void Awake()
    {
        cam = GetComponent<Camera>();
        defaultSize = cam.orthographicSize;
    }

    public void ZoomOut()
    {
        StopAllCoroutines();
        StartCoroutine(SmoothZoom(zoomedOutSize));
    }

    public void ZoomIn()
    {
        StopAllCoroutines();
        StartCoroutine(SmoothZoom(defaultSize));
    }

    private IEnumerator SmoothZoom(float targetSize)
    {
        while (Mathf.Abs(cam.orthographicSize - targetSize) > 0.05f)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, Time.deltaTime * zoomSpeed);
            yield return null;
        }

        cam.orthographicSize = targetSize;
    }
}
