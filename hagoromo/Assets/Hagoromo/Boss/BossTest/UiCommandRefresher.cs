using UnityEngine;
using TMPro; // TMP 쓴다면
public class UiCommandRefresher : MonoBehaviour
{
    public GameObject goWindow;        // 커맨드 창 루트
    public CanvasGroup cgWindow;       // 선택
    public Animator aWindow;           // 선택
    public TMP_InputField tmpInput;    // 선택 (없으면 비워둠)
    public Transform tWindow;          // 선택 (RectTransform)

    public void ShowFresh()
    {
        if (!goWindow) return;

        // 1) 활성 토글로 강제 리셋(부모 활성 보장 필요 시 최상위에서 토글)
        goWindow.SetActive(false);
        goWindow.SetActive(true);

        // 2) CanvasGroup 복구
        if (cgWindow)
        {
            cgWindow.alpha = 1f;
            cgWindow.interactable = true;
            cgWindow.blocksRaycasts = true;
        }

        // 3) Animator 리바인드로 스테이트 고착 해제
        if (aWindow)
        {
            aWindow.Rebind();
            aWindow.Update(0f);
            // 필요 트리거 다시 올리려면 여기서 SetTrigger 호출
        }

        // 4) 위치/스케일 혹시 0으로 남아있으면 복구(확실하지 않음)
        if (tWindow)
        {
            tWindow.localScale = Vector3.one;
            // tWindow.localPosition = Vector3.zero; // 원점 복구가 필요할 때만
        }

        // 5) 입력란 초기화 & 포커스
        if (tmpInput)
        {
            tmpInput.text = "";
            tmpInput.ActivateInputField();
            tmpInput.Select();
        }

        // 6) (World Space일 때) 정렬 보정 - Overlay Canvas 권장
        var canvas = goWindow.GetComponentInParent<Canvas>();
        if (canvas && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            canvas.overrideSorting = true;
            canvas.sortingOrder = 5000; // 충분히 큰 값
        }
    }

    public void Hide()
    {
        if (!goWindow) return;
        if (cgWindow) { cgWindow.alpha = 0f; cgWindow.interactable = false; cgWindow.blocksRaycasts = false; }
        goWindow.SetActive(false);
    }
}
