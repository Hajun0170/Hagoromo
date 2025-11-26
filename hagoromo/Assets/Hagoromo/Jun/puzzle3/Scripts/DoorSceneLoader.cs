using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class DoorSceneLoader : MonoBehaviour
{
    [Header("Scene Settings")]
    public int sceneNumber;   // 이동할 씬 빌드 인덱스

    [Header("UI Indicator (Optional)")]
    public GameObject circle; // 문 앞에 표시할 오브젝트 (예: 빛나는 원)

    private bool inArea = false;

    void Start()
    {
        if (circle) circle.SetActive(false);
    }

    void Update()
    {
        // 표시 ON/OFF
        if (circle) circle.SetActive(inArea);

        // 영역 안 + S키 → 씬 이동
        if (inArea && Input.GetKeyDown(KeyCode.S))
        {
            Map3Save.Instance.Clear = true;
            SceneManager.LoadScene(sceneNumber);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            inArea = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            inArea = false;
    }
}
