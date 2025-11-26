using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject pulser;
    public float speed;
    float originCameraSize = 5f; // 기본 카메라 크기
    public bool followPlayer = true;       // 따라갈지 말지 설정
    public Vector3 fixedPosition;          // 고정할 위치 (고정 모드일 때)
    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }
    void Update()
    {
        if (!followPlayer)
        {
            return;
        }

        var destination = player.position + Vector3.up - new Vector3(0, 0, 10);
        var dist = Vector2.Distance(destination, transform.position);
        if (dist > 2f)
            transform.position = Vector3.MoveTowards(transform.position, destination, Time.deltaTime * dist * 2);
    }
    public void LockCamera(Transform position, float zoom)
    {
        pulser.SetActive(false);
        LeanTween.move(gameObject, new Vector3(position.position.x, position.position.y, transform.position.z), 0.5f).setEase(LeanTweenType.easeInOutQuad);
        followPlayer = false;
        LeanTween.value(Camera.main.gameObject, Camera.main.orthographicSize, zoom, 0.5f)
        .setEase(LeanTweenType.easeOutQuad)
        .setOnUpdate((float val) =>
        {
            Camera.main.orthographicSize = val;
        });
    }
    public void UnlockCamera()
    {
        LeanTween.value(Camera.main.gameObject, Camera.main.orthographicSize, originCameraSize, 0.5f)
        .setEase(LeanTweenType.easeOutQuad)
        .setOnUpdate((float val) =>
        {
            Camera.main.orthographicSize = val;
        });
        followPlayer = true;
        pulser.SetActive(true);
    }
}
