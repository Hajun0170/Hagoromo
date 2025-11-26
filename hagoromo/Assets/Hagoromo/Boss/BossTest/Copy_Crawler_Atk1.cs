using UnityEngine;
using System.Collections;

public class Copy_Crawler_Atk1 : MonoBehaviour
{
    // 아래에서 손나옴
    public GameObject range, claw, bridge;

    [Header("Timing")]
    public float preDelay = 0f;     // 켜진 직후 살짝 텀 (선택)
    public float dashTime = 1f;     // 한 번 밀고 가는 시간
    public float dashDistance = 12; // 왼쪽으로 -12, 다시 +12
    public bool  useLocal = false;  // 로컬좌표 이동이면 true
    public bool  selfOffOnEnd = true; // 끝나면 이 오브젝트를 스스로 비활성화

    Coroutine co;
    Vector3 clawStartPos;

    void Awake()
    {
        if (claw)
            clawStartPos = useLocal ? claw.transform.localPosition : claw.transform.position;
    }

    void OnEnable()
    {
        // 매번 켜질 때마다 1회 실행
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(CoAttack());
    }

    void OnDisable()
    {
        if (co != null) { StopCoroutine(co); co = null; }
        // 안전 정리 + 위치 복귀
        if (range) range.SetActive(false);
        if (bridge) bridge.SetActive(false);

        if (claw)
        {
            // 진행 중인 트윈이 있다면 취소
            LeanTween.cancel(claw);
            claw.SetActive(false);
            if (useLocal) claw.transform.localPosition = clawStartPos;
            else          claw.transform.position     = clawStartPos;
        }
    }

    IEnumerator CoAttack()
    {
        if (preDelay > 0f) yield return new WaitForSeconds(preDelay);

        if (range)  range.SetActive(true);
        if (claw)   claw.SetActive(true);
        if (bridge) bridge.SetActive(true);

        // 1) 왼쪽(-distance)으로 대시
        float target1 = (useLocal ? claw.transform.localPosition.x : claw.transform.position.x) - dashDistance;
        bool done1 = false;
        if (useLocal) LeanTween.moveLocalX(claw, target1, dashTime).setOnComplete(() => done1 = true);
        else          LeanTween.moveX      (claw, target1, dashTime).setOnComplete(() => done1 = true);
        while (!done1) yield return null;

        if (bridge) bridge.SetActive(false);

        // 2) 오른쪽(+distance)으로 복귀
        float target2 = (useLocal ? claw.transform.localPosition.x : claw.transform.position.x) + dashDistance;
        bool done2 = false;
        if (useLocal) LeanTween.moveLocalX(claw, target2, dashTime).setOnComplete(() => done2 = true);
        else          LeanTween.moveX      (claw, target2, dashTime).setOnComplete(() => done2 = true);
        while (!done2) yield return null;

        if (claw)  claw.SetActive(false);
        if (range) range.SetActive(false);

        if (selfOffOnEnd) gameObject.SetActive(false); // ← 매니저가 WaitSelfOff로 기다릴 수 있음
    }
}
