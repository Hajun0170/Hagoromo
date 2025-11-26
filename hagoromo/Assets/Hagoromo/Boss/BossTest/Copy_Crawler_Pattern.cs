using System.Collections;
using UnityEngine;

public class Copy_Crawler_Pattern : Mob
{
    // --------------------------
    // Animator / Triggers
    // --------------------------
    [Header("Animator")]
    public Animator aBoss;
    [Tooltip("텔레그래프→어택 트리거를 함께 쏠지 여부")]
    public bool bUseTelegraphBeforeAttack = true;
    [Tooltip("텔레그래프 후 어택 트리거까지 리드(초)")]
    public float fTelegraphLead = 0f;

    [Header("Trigger Names (Animator)")]
    public string sTelegraphTrigger = "Telegraph";
    public string sRecoverTrigger   = "Recover";
    public string sAtk1Trigger      = "Atk_Claw";
    public string sAtk2Trigger      = "Atk_Fix";
    public string sAtk3Trigger      = "Atk_Web";
    public string sAtk4Trigger      = "Atk_Rhythm";
    public string sAtk5Trigger      = "Atk_Special";
    public string sDieTrigger       = "Die";

    // --------------------------
    // 공격 오브젝트 / 타이머
    // --------------------------
    [Header("Attack GameObjects")]
    public GameObject gAtk1, gAtk2, gAtk3, gAtk4, gAtk5, gAtkTimer;

    // --------------------------
    // 커맨드(딜) / index 브리지
    // --------------------------
    [Header("Command -> Index Bridge")]
    [Tooltip("index==1로 넘기기 위한 커맨드 누적 수")]
    public int iNeedIdx1 = 5;
    [Tooltip("index==2로 넘기기 위한 커맨드 누적 수")]
    public int iNeedIdx2 = 7;

    int iCmdCount = 0;
    int iPhaseForIndex = 0;     // 0: index1 대기, 1: index2 대기, 2: 이후
    bool bIdx1Sent = false, bIdx2Sent = false;

    // --------------------------
    // 다패턴
    // --------------------------
    public enum PatternType { PatternA_Default, PatternB, PatternC }
    [Header("Pattern Select")]
    public PatternType ePattern = PatternType.PatternA_Default;

    Coroutine coPattern;

    // --------------------------
    // 기존 로직 변수
    // --------------------------
    int index = 0;
    public void SetIndex(int i) => index = i;

    // ==========================
    // Lifecycle
    // ==========================
    void OnEnable()
    {
        Engage(); // Mob UI 켜기
        StartPattern(ePattern);
    }

    void OnDisable()
    {
        if (coPattern != null) { StopCoroutine(coPattern); coPattern = null; }
        // 커맨드 창은 안전하게 닫아둠
        if (gAtkTimer) gAtkTimer.SetActive(false);
        atkable = false;
    }

    // ==========================
    // Public API
    // ==========================
    /// <summary>플레이어 커맨드 성공 시 한 줄로 호출</summary>
    public void TryCommandHit(int iDamage = 1)
    {
        if (!atkable) return;
        Attacked(iDamage); // HP/UI 갱신은 Mob이 책임

        // 기존 index 분기와 연동하고 싶을 때
        iCmdCount++;
        if (!bIdx1Sent && iPhaseForIndex == 0 && iCmdCount >= iNeedIdx1)
        {
            SetIndex(1);
            bIdx1Sent = true; iPhaseForIndex = 1; iCmdCount = 0;
        }
        else if (!bIdx2Sent && iPhaseForIndex == 1 && iCmdCount >= iNeedIdx2)
        {
            SetIndex(2);
            bIdx2Sent = true; iPhaseForIndex = 2; iCmdCount = 0;
        }

        if (HP <= 0) Die();
    }

    public void StartPattern(PatternType p)
    {
        if (coPattern != null) { StopCoroutine(coPattern); coPattern = null; }
        ePattern = p;
        ResetIndexBridge();

        switch (ePattern)
        {
            case PatternType.PatternA_Default:
                coPattern = StartCoroutine(Coroutine_PatternA_Default());
                break;
            case PatternType.PatternB:
                coPattern = StartCoroutine(Coroutine_PatternB());
                break;
            case PatternType.PatternC:
                coPattern = StartCoroutine(Coroutine_PatternC());
                break;
        }
    }

    public void NextPattern()
    {
        var next = (int)ePattern + 1;
        var len = System.Enum.GetNames(typeof(PatternType)).Length;
        StartPattern((PatternType)(next % len));
    }

    // ==========================
    // 공통 유틸
    // ==========================
    void ResetIndexBridge()
    {
        iCmdCount = 0; iPhaseForIndex = 0; bIdx1Sent = bIdx2Sent = false;
        index = 0;
    }

    IEnumerator OpenCommandWindow(float fSec)
    {
        atkable = true;
        if (gAtkTimer) gAtkTimer.SetActive(true);
        yield return new WaitForSeconds(fSec);
        atkable = false;
        if (gAtkTimer) gAtkTimer.SetActive(false);
    }

    void PlayAttackTriggers(string sAttackTrigger)
    {
        if (!aBoss) return;

        if (bUseTelegraphBeforeAttack && !string.IsNullOrEmpty(sTelegraphTrigger))
        {
            aBoss.ResetTrigger(sTelegraphTrigger);
            aBoss.SetTrigger(sTelegraphTrigger);
            if (fTelegraphLead > 0f)
                StartCoroutine(CoDelayedAttackTrigger(sAttackTrigger, fTelegraphLead));
            else
            {
                if (!string.IsNullOrEmpty(sAttackTrigger))
                {
                    aBoss.ResetTrigger(sAttackTrigger);
                    aBoss.SetTrigger(sAttackTrigger);
                }
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(sAttackTrigger))
            {
                aBoss.ResetTrigger(sAttackTrigger);
                aBoss.SetTrigger(sAttackTrigger);
            }
        }
    }

    IEnumerator CoDelayedAttackTrigger(string sAttackTrigger, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (!aBoss || string.IsNullOrEmpty(sAttackTrigger)) yield break;
        aBoss.ResetTrigger(sAttackTrigger);
        aBoss.SetTrigger(sAttackTrigger);
    }

    void PlayRecoverTrigger()
    {
        if (!aBoss || string.IsNullOrEmpty(sRecoverTrigger)) return;
        aBoss.ResetTrigger(sRecoverTrigger);
        aBoss.SetTrigger(sRecoverTrigger);
    }

    void Die()
    {
        if (coPattern != null) { StopCoroutine(coPattern); coPattern = null; }
        atkable = false;
        if (gAtkTimer) gAtkTimer.SetActive(false);
        if (aBoss && !string.IsNullOrEmpty(sDieTrigger))
        {
            aBoss.ResetTrigger(sDieTrigger);
            aBoss.SetTrigger(sDieTrigger);
        }
        enabled = false;
    }

    // ==========================
    // 패턴 A: 기존 로직 + 매니저 기능 통합
    // ==========================
    IEnumerator Coroutine_PatternA_Default()
    {
        while (true)
        {
            ResetIndexBridge();
            yield return null;

            // === Atk1 ===
            if (gAtk1) gAtk1.SetActive(true);
            PlayAttackTriggers(sAtk1Trigger);
            yield return new WaitForSeconds(3f);

            // 커맨드 윈도우 (기존: 2초)
            yield return OpenCommandWindow(2f);

            // === Atk2 ===
            if (gAtk2) gAtk2.SetActive(true);
            PlayAttackTriggers(sAtk2Trigger);
            yield return new WaitUntil(() => index == 1); // 기존 분기
            yield return new WaitForSeconds(2f);
            PlayRecoverTrigger();

            // === Atk3 ===
            if (gAtk3) gAtk3.SetActive(true);
            PlayAttackTriggers(sAtk3Trigger);
            yield return new WaitForSeconds(3f);

            // === Atk4 ===
            if (gAtk4) gAtk4.SetActive(true);
            PlayAttackTriggers(sAtk4Trigger);
            yield return new WaitUntil(() => index == 2); // 기존 분기

            // === Atk5 ===
            if (gAtk5) gAtk5.SetActive(true);
            PlayAttackTriggers(sAtk5Trigger);
            yield return new WaitForSeconds(3f);
            PlayRecoverTrigger();

            // 종료/루프 처리
            if (HP <= 0)
            {
                print("GameClear");
                break;
            }
            yield return new WaitForSeconds(1f);
            index = 0;
        }
    }

    // ==========================
    // 패턴 B/C: 틀만 제공 (원하는 흐름으로 채워 넣기)
    // ==========================
    IEnumerator Coroutine_PatternB()
    {
        while (true)
        {
            ResetIndexBridge();
            yield return null;

            // 예) 빠른 텔레그래프 후 Claw → 즉시 윈도우 → Web 확산 → Rhythm 분기
            if (gAtk1) gAtk1.SetActive(true);
            PlayAttackTriggers(sAtk1Trigger);
            yield return new WaitForSeconds(1.5f);
            yield return OpenCommandWindow(1.2f);

            if (gAtk3) gAtk3.SetActive(true);
            PlayAttackTriggers(sAtk3Trigger);
            yield return new WaitForSeconds(2.2f);

            if (gAtk4) gAtk4.SetActive(true);
            PlayAttackTriggers(sAtk4Trigger);
            yield return new WaitUntil(() => index == 2);

            if (HP <= 0) { print("GameClear"); break; }
            yield return new WaitForSeconds(0.8f);
            index = 0;
        }
    }

    IEnumerator Coroutine_PatternC()
    {
        while (true)
        {
            ResetIndexBridge();
            yield return null;

            // 예) Fix(그랩) 성공 유도 → 창 열기 → Special
            if (gAtk2) gAtk2.SetActive(true);
            PlayAttackTriggers(sAtk2Trigger);
            yield return new WaitUntil(() => index == 1);
            yield return OpenCommandWindow(1.6f);

            if (gAtk5) gAtk5.SetActive(true);
            PlayAttackTriggers(sAtk5Trigger);
            yield return new WaitForSeconds(2.5f);

            if (HP <= 0) { print("GameClear"); break; }
            yield return new WaitForSeconds(1.0f);
            index = 0;
        }
    }

    // ==========================
    // (선택) 애니메이션 이벤트 훅
    //  - 필요 시 클립에서 정확 프레임 호출
    // ==========================
    public void Ev_OpenCmd(float sec)  { StartCoroutine(OpenCommandWindow(sec)); }
    public void Ev_CloseCmd()          { atkable = false; if (gAtkTimer) gAtkTimer.SetActive(false); }
    public void Ev_AttackSpawn_Claw()  { if (gAtk1) gAtk1.SetActive(true); }
    public void Ev_AttackSpawn_Fix()   { if (gAtk2) gAtk2.SetActive(true); }
    public void Ev_AttackSpawn_Web()   { if (gAtk3) gAtk3.SetActive(true); }
    public void Ev_AttackSpawn_Rhythm(){ if (gAtk4) gAtk4.SetActive(true); }
    public void Ev_AttackSpawn_Special(){ if (gAtk5) gAtk5.SetActive(true); }
    public void Ev_AttackEnd_Claw()    { if (gAtk1) gAtk1.SetActive(false); }
    public void Ev_AttackEnd_Fix()     { if (gAtk2) gAtk2.SetActive(false); }
    public void Ev_AttackEnd_Web()     { if (gAtk3) gAtk3.SetActive(false); }
    public void Ev_AttackEnd_Rhythm()  { if (gAtk4) gAtk4.SetActive(false); }
    public void Ev_AttackEnd_Special() { if (gAtk5) gAtk5.SetActive(false); }
}
