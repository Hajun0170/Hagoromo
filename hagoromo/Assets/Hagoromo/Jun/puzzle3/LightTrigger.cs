using UnityEngine;

public class LightTrigger : MonoBehaviour
{
    [Header("Objects to Show")]
    public GameObject platformGroup;      // 발판 묶음
    public GameObject targetObject;       // 따로 지정할 오브젝트

    void Start()
    {
        // 시작 시 모두 안 보이게
        if (platformGroup != null)
            platformGroup.SetActive(false);

        if (targetObject != null)
            targetObject.SetActive(false);
    }

    void OnMouseDown()
    {
        // 클릭하면 발판 그룹 켜기
        if (platformGroup != null)
            platformGroup.SetActive(true);

        // 추가 오브젝트도 켜기
        if (targetObject != null)
            targetObject.SetActive(true);
    }
}
