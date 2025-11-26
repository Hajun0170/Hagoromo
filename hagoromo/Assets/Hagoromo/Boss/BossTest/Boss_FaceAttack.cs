using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class Boss_FaceAttack : MonoBehaviour
{
    public enum ArmChoice { Left, Right, Both, Random }

    public System.Action OnPatternEnd;

    [System.Serializable]
    public class TargetSlot
    {
        public Transform point;        // 필수: 내려찍을 위치
        public GameObject warnLine;    // 선택: 경고 라인/영역(기본 비활성로 둬야 함)
        public GameObject hitbox;      // 선택: 충돌 판정(내려찍는 동안 on)
        public ArmChoice arm = ArmChoice.Both; // 이 타겟을 내려찍을 팔
    }

    [Header("Parts")]
    public GameObject body;            // 정면부 몸통(기본 비활성)
    public GameObject armLeft;         // 팔
    public GameObject armRight;
    public Transform armsHome;         // 팔 복귀 기준(없으면 body 위치 사용)

    [Header("Targets (씬 오브젝트로 채움)")]
    public List<TargetSlot> targets = new();

    [Header("Timings")]
    public int   repeatCount   = 2;      // 몇 번 반복할지
    public float warnTime      = 1.6f;   // 경고 라인 표시 시간(총)
    public float bodyLead      = 1.0f;   // 팔 내려찍기 bodyLead초 전에 몸통 등장 연출
    public float smashTime     = 0.35f;  // 내려찍는 데 걸리는 시간
    public float holdOnGround  = 0.08f;  // 바닥에 닿아있는 짧은 시간
    public float recoverTime   = 0.30f;  // 복귀 시간
    public float betweenHits   = 0.40f;  // 반복 간 텀

    [Header("Options")]
    public bool preventImmediateRepeat = true; // 같은 타겟 연속 금지
    public bool selfOffOnEnd           = true; // 끝나면 이 오브젝트 비활성화

    // ---------------- Body Intro / Outro FX ----------------
    public enum BodyIntroStyle { Fade, Slide, ScalePop, FadeSlide }

    [Header("Body Intro/Outro FX")]
    public bool  bodyUseIntro   = true;
    public BodyIntroStyle bodyIntroStyle = BodyIntroStyle.FadeSlide;
    public float bodyIntroTime  = 0.35f;                 // 등장 연출 기본 시간 (실제로는 bodyLead와 중 더 짧은 값 사용)
    public Vector3 bodySlideOffset = new Vector3(0f, 2.0f, 0f); // 위에서 내려오는 느낌
    public float bodyPopOvershoot = 1.08f;               // ScalePop 시 살짝 커졌다 돌아오기

    public bool  bodyUseOutro   = false;                 // 끝에 사라지는 연출 사용
    public float bodyOutroTime  = 0.20f;

    // 내부 캐시 (Body 연출용)
    readonly List<SpriteRenderer> _bodySrs = new List<SpriteRenderer>();
    Vector3 _bodyPos0, _bodyScale0;
    bool _bodyCached = false;

    Coroutine co;

    void OnEnable()
    {
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(CoPattern());
    }

    void OnDisable()
    {
        if (co != null) { StopCoroutine(co); co = null; }

        // 안전 정리
        if (body) { LeanTween.cancel(body); RestoreBodyTransformAndAlpha(); body.SetActive(false); }
        if (armLeft)  { LeanTween.cancel(armLeft);  armLeft.SetActive(false); }
        if (armRight) { LeanTween.cancel(armRight); armRight.SetActive(false); }
        foreach (var t in targets)
        {
            if (t?.warnLine)  t.warnLine.SetActive(false);
            if (t?.hitbox)    t.hitbox.SetActive(false);
        }
    }

    IEnumerator CoPattern()
    {
        // 유효성 체크
        var validIdx = new List<int>();
        for (int i = 0; i < targets.Count; i++)
            if (targets[i] != null && targets[i].point != null)
                validIdx.Add(i);

        if (validIdx.Count == 0)
        {
            Debug.LogWarning($"{name}: FaceAttack targets가 비었거나 point 미설정. 패턴 스킵.");
            if (selfOffOnEnd) gameObject.SetActive(false);
            yield break;
        }

        CacheBodyIfNeeded();
        int last = -1;

        for (int r = 0; r < Mathf.Max(1, repeatCount); r++)
        {
            // 타겟 선택
            int idx = PickIndex(validIdx, last);
            last = idx;
            var slot = targets[idx];
            Vector3 p = slot.point.position;

            // 1) 경고 라인 켜기
            if (slot.warnLine)
            {
                slot.warnLine.transform.position = p; // 필요시 정렬/회전도 여기서 조정
                slot.warnLine.SetActive(true);
            }

            // 2) 경고 시간 중 'bodyLead' 이전까지 대기
            float lead = Mathf.Clamp(bodyLead, 0f, warnTime);
            float preIntroWait = Mathf.Max(0f, warnTime - lead);
            if (preIntroWait > 0f) yield return new WaitForSeconds(preIntroWait);

            // 3) 몸통 등장 연출 (lead 시간 동안)
            if (bodyUseIntro)
                yield return StartCoroutine(PlayBodyIntro(Mathf.Min(lead, bodyIntroTime)));
            else
            {
                // 연출 없이 즉시 표시
                if (body) { body.SetActive(true); SetBodyAlpha(1f); RestoreBodyTransformAndAlpha(); }
                if (lead > 0f) yield return new WaitForSeconds(lead);
            }

            // 4) 경고 라인 끄기
            if (slot.warnLine) slot.warnLine.SetActive(false);

            // 5) 팔 내려찍기 + 히트박스
            yield return StartCoroutine(SmashTo(p, slot.arm, slot.hitbox));

            // 6) 반복 간 텀
            if (betweenHits > 0f) yield return new WaitForSeconds(betweenHits);
        }

        // 종료 정리: Outro 사용/미사용
        if (bodyUseOutro && body)
            yield return StartCoroutine(PlayBodyOutro(bodyOutroTime));
        else
        {
            if (body) { body.SetActive(false); RestoreBodyTransformAndAlpha(); }
        }

        // 종료 알림
        OnPatternEnd?.Invoke();

        if (selfOffOnEnd) gameObject.SetActive(false);
    }

    int PickIndex(List<int> valid, int last)
    {
        if (!preventImmediateRepeat || valid.Count <= 1 || last < 0)
            return valid[Random.Range(0, valid.Count)];

        // 직전 타겟 제외
        var list = new List<int>(valid);
        list.Remove(last);
        return list[Random.Range(0, list.Count)];
    }

    IEnumerator SmashTo(Vector3 targetPos, ArmChoice which, GameObject hitbox)
    {
        // 히트박스 on
        if (hitbox) hitbox.SetActive(true);

        Vector3 home = (armsHome ? armsHome.position
                                 : (body ? body.transform.position : targetPos + Vector3.up * 5f));

        // 홈 세팅
        if (armLeft)
        {
            armLeft.SetActive(true);
            armLeft.transform.position = home + new Vector3(-1.5f, 0f, 0f);
        }
        if (armRight)
        {
            armRight.SetActive(true);
            armRight.transform.position = home + new Vector3( 1.5f, 0f, 0f);
        }

        // 어떤 팔 쓸지 결정
        bool useL, useR;
        switch (which)
        {
            case ArmChoice.Left:   useL = true;  useR = false; break;
            case ArmChoice.Right:  useL = false; useR = true;  break;
            case ArmChoice.Both:   useL = true;  useR = true;  break;
            case ArmChoice.Random:
            default:
                if (Random.value < 0.5f) { useL = true; useR = false; }
                else { useL = false; useR = true; }
                break;
        }

        int need = (useL && armLeft ? 1 : 0) + (useR && armRight ? 1 : 0);
        if (need == 0)
        {
            if (hitbox) hitbox.SetActive(false);
            yield break;
        }

        int done = 0; System.Action onDone = () => done++;

        // 내려찍기
        if (useL && armLeft)
            LeanTween.move(armLeft,  new Vector3(targetPos.x - 1f, targetPos.y, targetPos.z), smashTime)
                     .setEaseOutQuad()
                     .setOnComplete(onDone);

        if (useR && armRight)
            LeanTween.move(armRight, new Vector3(targetPos.x + 1f, targetPos.y, targetPos.z), smashTime)
                     .setEaseOutQuad()
                     .setOnComplete(onDone);

        // 두 팔(혹은 한 팔) 내려갈 때까지 대기
        while (done < need) yield return null;

        // 잠깐 유지(히트 판정 유지)
        if (holdOnGround > 0f) yield return new WaitForSeconds(holdOnGround);

        // 히트박스 off
        if (hitbox) hitbox.SetActive(false);

        // 복귀
        done = 0;
        if (useL && armLeft)
            LeanTween.move(armLeft,  home + new Vector3(-1.5f, 0f, 0f), recoverTime)
                     .setEaseInQuad()
                     .setOnComplete(() => { armLeft.SetActive(false); onDone(); });

        if (useR && armRight)
            LeanTween.move(armRight, home + new Vector3( 1.5f, 0f, 0f), recoverTime)
                     .setEaseInQuad()
                     .setOnComplete(() => { armRight.SetActive(false); onDone(); });

        while (done < need) yield return null;
    }

    // =========================
    // Body 연출 유틸
    // =========================
    void CacheBodyIfNeeded()
    {
        if (_bodyCached) return;
        _bodySrs.Clear();
        if (body)
        {
            body.GetComponentsInChildren(true, _bodySrs);
            _bodyPos0   = body.transform.position;
            _bodyScale0 = body.transform.localScale;
        }
        _bodyCached = true;
    }

    void SetBodyAlpha(float a)
    {
        for (int i = 0; i < _bodySrs.Count; i++)
        {
            var sr = _bodySrs[i];
            if (!sr) continue;
            var c = sr.color; c.a = a; sr.color = c;
        }
    }

    void RestoreBodyTransformAndAlpha()
    {
        if (!body) return;
        body.transform.position   = _bodyPos0;
        body.transform.localScale = _bodyScale0;
        SetBodyAlpha(1f);
    }

    IEnumerator PlayBodyIntro(float dur)
    {
        if (!body) yield break;

        // 혹시 남아있는 트윈 취소
        LeanTween.cancel(body);

        // 기본 셋업
        body.SetActive(true);
        body.transform.position   = _bodyPos0;
        body.transform.localScale = _bodyScale0;

        if (dur <= 0f)
        {
            SetBodyAlpha(1f);
            yield break;
        }

        switch (bodyIntroStyle)
        {
            case BodyIntroStyle.Fade:
            {
                SetBodyAlpha(0f);
                float t = 0f;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    SetBodyAlpha(Mathf.Clamp01(t / dur));
                    yield return null;
                }
                SetBodyAlpha(1f);
                break;
            }
            case BodyIntroStyle.Slide:
            {
                SetBodyAlpha(1f);
                var from = _bodyPos0 + bodySlideOffset;
                var to   = _bodyPos0;
                float t = 0f;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float k = Mathf.Clamp01(t / dur);
                    body.transform.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, k));
                    yield return null;
                }
                body.transform.position = _bodyPos0;
                break;
            }
            case BodyIntroStyle.ScalePop:
            {
                SetBodyAlpha(1f);
                var from = _bodyScale0 * bodyPopOvershoot;
                var to   = _bodyScale0;
                float t = 0f;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float k = Mathf.Clamp01(t / dur);
                    // easeOutBack 비슷하게
                    k = Mathf.Sin(k * Mathf.PI * 0.5f);
                    body.transform.localScale = Vector3.LerpUnclamped(from, to, k);
                    yield return null;
                }
                body.transform.localScale = _bodyScale0;
                break;
            }
            case BodyIntroStyle.FadeSlide:
            default:
            {
                SetBodyAlpha(0f);
                var from = _bodyPos0 + bodySlideOffset;
                var to   = _bodyPos0;
                float t = 0f;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float k = Mathf.Clamp01(t / dur);
                    SetBodyAlpha(k);
                    body.transform.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, k));
                    yield return null;
                }
                body.transform.position = _bodyPos0;
                SetBodyAlpha(1f);
                break;
            }
        }
    }

    IEnumerator PlayBodyOutro(float dur)
    {
        if (!body) yield break;

        LeanTween.cancel(body);

        if (dur <= 0f)
        {
            body.SetActive(false);
            RestoreBodyTransformAndAlpha();
            yield break;
        }

        // 연출 역방향: FadeSlide는 Fade+Slide 위쪽으로
        switch (bodyIntroStyle)
        {
            case BodyIntroStyle.Fade:
            {
                float startA = 1f;
                float t = 0f;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float k = 1f - Mathf.Clamp01(t / dur);
                    SetBodyAlpha(startA * k);
                    yield return null;
                }
                break;
            }
            case BodyIntroStyle.Slide:
            {
                var from = _bodyPos0;
                var to   = _bodyPos0 + bodySlideOffset;
                float t = 0f;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float k = Mathf.Clamp01(t / dur);
                    body.transform.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, k));
                    yield return null;
                }
                break;
            }
            case BodyIntroStyle.ScalePop:
            {
                var from = _bodyScale0;
                var to   = _bodyScale0 * 0.9f;
                float t = 0f;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float k = Mathf.Clamp01(t / dur);
                    body.transform.localScale = Vector3.Lerp(from, to, k);
                    yield return null;
                }
                break;
            }
            case BodyIntroStyle.FadeSlide:
            default:
            {
                float t = 0f;
                var from = _bodyPos0;
                var to   = _bodyPos0 + bodySlideOffset;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float k = 1f - Mathf.Clamp01(t / dur);
                    SetBodyAlpha(k);
                    body.transform.position = Vector3.Lerp(from, to, 1f - k); // 위로 빠짐
                    yield return null;
                }
                break;
            }
        }

        body.SetActive(false);
        RestoreBodyTransformAndAlpha();
    }
}
