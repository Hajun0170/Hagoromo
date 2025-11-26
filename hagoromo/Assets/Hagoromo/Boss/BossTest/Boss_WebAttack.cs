using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
public class Boss_WebAttack : MonoBehaviour
{
    [Header("Refs")]
    public GameObject webLine;            // 거미줄 오브젝트(기본 비활성 권장)
    public GameObject bossBody;           // 보스 본체(모델 루트)
    public Animator bossAnim;             // 선택: 올라가기/내려오기 트리거에 사용
    public Transform webOrigin;           // 선택: 줄 시작점(보스 발밑 등)
    public GameObject faceAttackObj;      // 정면부 패턴 컨테이너(비활성 시작, 내부에 Boss_FaceAttack 붙음)

    [Header("Timings")]
    public float webShowDelay   = 0.3f;   // 줄 먼저 살짝 보여주기
    public float climbHeight    = 15f;    // 올라갈 높이
    public float climbTime      = 1.2f;   // 올라가는 시간
    public float webHoldWhileUp = 0.5f;   // 위에서 줄만 잠깐 더 보이는 시간
    public float descendTime    = 1.2f;   // 내려오는 시간

    [Header("Options")]
    public bool  attachWebToBoss = true;  // 줄을 보스에 붙여 같이 움직일지
    public bool  scaleWebOnMove  = true;  // 줄을 이동 대신 Y-스케일 애니로 뻗기/줄이기
    public bool  selfOffOnEnd    = true;  // 끝나면 이 패턴 오브젝트를 끌지

    Vector3 startPos;
    Coroutine co;

    void OnEnable()
    {
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(CoWebAttack());
    }

    void OnDisable()
    {
        if (co != null) { StopCoroutine(co); co = null; }
        // 안전 정리
        if (webLine)
        {
            LeanTween.cancel(webLine);
            webLine.SetActive(false);
            if (attachWebToBoss) webLine.transform.SetParent(null);
        }
    }

    IEnumerator CoWebAttack()
    {
        if (!bossBody)
        {
            Debug.LogWarning($"{name}: bossBody 미지정");
            yield break;
        }

        startPos = bossBody.transform.position;

        // 0) 줄 준비
        if (webLine)
        {
            if (webOrigin) webLine.transform.position = webOrigin.position;

            webLine.SetActive(true);

            if (attachWebToBoss)
                webLine.transform.SetParent(bossBody.transform, worldPositionStays: true);

            if (scaleWebOnMove)
            {
                // 길이 0 → 1 (Y스케일로 뻗는 연출 가정)
                webLine.transform.localScale = new Vector3(1f, 0f, 1f);
            }
        }

        // 줄 먼저 보여주기
        if (webShowDelay > 0f) yield return new WaitForSeconds(webShowDelay);

        // 1) 올라가기
        if (bossAnim) bossAnim.SetTrigger("Web_Up");

        // 줄 연출
        if (webLine)
        {
            if (scaleWebOnMove)
            {
                LeanTween.scaleY(webLine, 1f, climbTime).setEaseOutQuad();
            }
            else if (!attachWebToBoss)
            {
                // 줄이 보스에 붙지 않는 경우, 위치도 같이 올려준다
                Vector3 webTarget = webLine.transform.position + Vector3.up * climbHeight;
                LeanTween.moveY(webLine, webTarget.y, climbTime).setEaseOutQuad();
            }
            // attachWebToBoss=true + scaleWebOnMove=false 인 경우: 보스만 올라가고 줄은 붙어 있음
        }

        // 보스 상승
        LeanTween.moveY(bossBody, startPos.y + climbHeight, climbTime).setEaseOutQuad();
        yield return new WaitForSeconds(climbTime);

        // 위에서 줄만 잠시 더 보이기
        if (webHoldWhileUp > 0f) yield return new WaitForSeconds(webHoldWhileUp);

        // 2) 정면부 패턴 실행 → 종료까지 "이벤트 or 비활성화"로 대기
        bool faceDone = false;
        if (faceAttackObj)
        {
            var face = faceAttackObj.GetComponent<Boss_FaceAttack>();
            if (face != null)
            {
                // ★ 종료 콜백 구독
                System.Action handler = null;
                handler = () => { faceDone = true; };
                face.OnPatternEnd += handler;

                faceAttackObj.SetActive(true);

                // ★ 이벤트 or activeSelf 비활성 중 하나가 끝나는 시점까지 대기
                yield return new WaitUntil(() => faceDone || !faceAttackObj.activeSelf);

                // ★ 구독 해제
                face.OnPatternEnd -= handler;
            }
            else
            {
                // 컴포넌트가 없으면 활성/비활성로만 감지
                faceAttackObj.SetActive(true);
                yield return new WaitWhile(() => faceAttackObj.activeSelf);
            }
        }

        // 3) 내려오기(역순)
        if (bossAnim) bossAnim.SetTrigger("Web_Down");

        // 혹시 올라가며 비활성화했다면 여기서 켜기(이 스크립트는 비활성화하지 않음)
        if (!bossBody.activeSelf) bossBody.SetActive(true);

        // 보스 하강
        LeanTween.moveY(bossBody, startPos.y, descendTime).setEaseInQuad();

        // 줄 처리
        if (webLine)
        {
            if (scaleWebOnMove)
            {
                // 스케일로 줄이기
                LeanTween.scaleY(webLine, 0f, descendTime).setEaseInQuad()
                         .setOnComplete(() =>
                         {
                             webLine.SetActive(false);
                             if (attachWebToBoss) webLine.transform.SetParent(null);
                         });
            }
            else if (!attachWebToBoss)
            {
                // 위치로 내리기
                float destY = (webOrigin ? webOrigin.position.y : startPos.y);
                LeanTween.moveY(webLine, destY, descendTime).setEaseInQuad()
                         .setOnComplete(() =>
                         {
                             webLine.SetActive(false);
                         });
            }
            else
            {
                // 붙어 있고 스케일도 안 쓴 경우: 그냥 꺼줌
                webLine.SetActive(false);
                if (attachWebToBoss) webLine.transform.SetParent(null);
            }
        }

        yield return new WaitForSeconds(descendTime);

        // 4) 종료
        if (selfOffOnEnd) gameObject.SetActive(false);
    }
}
