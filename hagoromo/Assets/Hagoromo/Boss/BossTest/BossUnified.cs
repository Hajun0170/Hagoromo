using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

/// 통합 보스 컨트롤러
/// - 이 컴포넌트 하나만 보스 루트에 붙이면 됨.
/// - Mob을 상속: HP/S UI, atkable 등 단일 소스 유지
public class BossUnified : Mob
{
    [Header("Segmented HP (Hollow-Knight style)")]
    public int maxChunks = 10;        // 총 칸 수
    public int curChunks = 10;        // 현재 남은 칸
    public bool clampHpToChunks = true; // Mob.HP를 curChunks와 동기화할지

    [Header("HP UI (선택)")]
    public List<GameObject> hpIcons = new(); // 씬에 배치한 초록 사각형 아이콘들을 좌→우 순서로 넣기



    [Header("Phase2 / Death")]
    public bool autoPhase2OnHalf = true;
    public string sPhase2EnterTrigger = "Boss_Giantization"; // 절반 도달 시 재생할 애니 트리거명
    public string sDieTrigger = "Die";                        // 사망 모션 트리거
    public UnityEngine.Events.UnityEvent OnDeath;             // 사망 이벤트(사운드, 드랍 등)
    bool bPhase2TriggeredOnce = false;       // 중복 방지


    [Header("Animator / UI")]
    public Animator aBoss;
    public GameObject gCmdTimer;          // 커맨드 타이머(선택)

    // ===========================
    // 패턴 슬롯 구조체
    // ===========================
    [System.Serializable]
    public class PatternSlot
    {
        [Header("Object & Timing")]
        public GameObject gPattern;       // 등장시킬 오브젝트(활성화 = 실행 시작)
        [Tooltip("활성 직후 자동으로 꺼질 시간이면 >0 (초). 0이면 외부/자체에서 끌 때까지 유지")]
        public float fAutoDeactivateAfter = 0f;
        [Tooltip("오브젝트가 스스로 꺼질 때까지 기다리기")]
        public bool bWaitSelfOff = false;
        [Tooltip("이 슬롯 끝에서 index=0으로 리셋할지")]
        public bool bResetIndexAfter = true;

        [Header("Animation Triggers (1회)")]
        public string sTelegraphTrigger = "Telegraph";
        public float fTelegraphLead = 0f; // 텔레그래프 후 Attack까지 딜레이
        public string sAttackTrigger = "Atk_Claw";
        public string sRecoverTrigger = "Recover"; // 종료 시 살짝 정리 모션

        [Header("Command Window / Index Gates")]
        [Tooltip("이 슬롯에서 커맨드 창을 열 시간(초). 0이면 열지 않음")]
        public float fOpenCmdWindowSec = 0f;
        [Tooltip("index==1을 기다림")]
        public bool bWaitIndex1 = false;
        [Tooltip("index==2를 기다림")]
        public bool bWaitIndex2 = false;
        [Tooltip("추가 대기(초)")]
        public float fExtraWaitAfter = 0f;

        // 유효성 체크
        public bool IsValid() => gPattern != null;
    }

    // ===========================
    // 페이즈/시퀀스 설정
    // ===========================
    public enum SequenceMode { Sequential, Random, Shuffle, Weighted }

    [Header("Phase 1 Slots (모두 비활성 시작)")]
    public List<PatternSlot> aPhase1 = new List<PatternSlot>();
    [Header("Phase 2 Slots (모두 비활성 시작)")]
    public List<PatternSlot> aPhase2 = new List<PatternSlot>();

    [Header("Sequence / 반복")]
    public SequenceMode ePhase1Mode = SequenceMode.Sequential;
    public SequenceMode ePhase2Mode = SequenceMode.Sequential;
    public bool bLoopPhase1 = true;
    public bool bLoopPhase2 = true;
    public float fGapBetweenSlots = 0.2f;

    [Header("Weighted (선택) - 길이는 슬롯 수와 동일")]
    public List<float> aPhase1Weights = new List<float>();
    public List<float> aPhase2Weights = new List<float>();

    [Header("Phase 2 전환")]
    public bool bUseHpThreshold = true;
    public int iHpThresholdPhase2 = 50;           // HP <= 임계 → 페이즈2
    public bool bInterruptOnPhaseChange = false;   // true: 즉시 인터럽트

    [Header("커맨드 → index 브리지(매니저가 처리)")]
    public bool bUseManagerIndexBridge = true;     // true면 본 스크립트가 index==1/2를 밀어줌
    public int iNeedIdx1 = 3;
    public int iNeedIdx2 = 5;

    // ===========================
    // 런타임 상태
    // ===========================
    int iPhase = 1;                 // 1 or 2
    int iCurIdxP1 = -1, iCurIdxP2 = -1;
    List<int> bagP1 = new List<int>(); // 셔플용
    List<int> bagP2 = new List<int>();

    // index 게이트용 (패턴 외부 관리)
    int iIndex = 0;   // 기존 패턴의 index 역할
    int iCmdCount = 0;
    int iBrPhase = 0; // 0->idx1 대기, 1->idx2 대기
    bool bDead = false;
    Coroutine coRun;

    // ===========================
    // 수명주기
    // ===========================
    void OnEnable()
    {
        Engage(); // Mob UI 켜기

        curChunks = Mathf.Clamp(curChunks <= 0 ? maxChunks : curChunks, 1, maxChunks);
        if (clampHpToChunks) HP = curChunks;
        UpdateHpUi();

        // 안전: 시작 시 모든 슬롯 오브젝트 끄기
        foreach (var s in aPhase1) if (s.IsValid()) s.gPattern.SetActive(false);
        foreach (var s in aPhase2) if (s.IsValid()) s.gPattern.SetActive(false);

        // 시작 시 칸/HP 정리
        curChunks = (curChunks <= 0) ? maxChunks : Mathf.Clamp(curChunks, 0, maxChunks);
        if (clampHpToChunks) HP = curChunks;
        UpdateHpUi();

        iPhase = 1;
        iCurIdxP1 = iCurIdxP2 = -1;
        bagP1.Clear(); bagP2.Clear();
        iIndex = 0; iCmdCount = 0; iBrPhase = 0;

        if (coRun != null) StopCoroutine(coRun);
        coRun = StartCoroutine(CoRun());
    }

    void OnDisable()
    {
        if (coRun != null) { StopCoroutine(coRun); coRun = null; }
        CloseCmdWindow();
        // 모든 슬롯 안전 종료
        foreach (var s in aPhase1) if (s.IsValid()) s.gPattern.SetActive(false);
        foreach (var s in aPhase2) if (s.IsValid()) s.gPattern.SetActive(false);
    }

    // ===========================
    // 외부 API
    // ===========================
    /// 커맨드 성공 시 호출(딜+index 브리지)
    public void TryCommandHit(int iDamage = 1)
    {
        if (!atkable) return;
        Attacked(iDamage);

        if (bUseManagerIndexBridge)
        {
            iCmdCount++;
            if (iBrPhase == 0 && iCmdCount >= iNeedIdx1) { SetIndex(1); iBrPhase = 1; iCmdCount = 0; }
            else if (iBrPhase == 1 && iCmdCount >= iNeedIdx2) { SetIndex(2); iBrPhase = 2; iCmdCount = 0; }
        }

        if (HP <= 0) ForcePhase2(true); // 필요시 여기서도 페이즈 체크 가능
    }

    /// 강제 페이즈2 전환(옵션: 인터럽트)
    public void ForcePhase2(bool bInterrupt = false)
    {
        if (iPhase == 2) return;
        iPhase = 2;
        if (bInterrupt)
        {
            // 활성 슬롯이 있다면 즉시 끊기
            // (CoRun 루프가 바로 다음 슬롯으로 넘어감)
            StopAllSlots();
        }
    }

    /// 런타임에 슬롯 추가
    public void AddSlot(PatternSlot s, int toPhase = 1, float weight = 1f)
    {
        if (s == null || !s.IsValid()) return;
        s.gPattern.SetActive(false);
        if (toPhase == 1) { aPhase1.Add(s); aPhase1Weights.Add(Mathf.Max(0f, weight)); }
        else { aPhase2.Add(s); aPhase2Weights.Add(Mathf.Max(0f, weight)); }
    }

    // ===========================
    // 내부 루프
    // ===========================
    IEnumerator CoRun()
    {
        while (true)
        {
            // HP 임계 기반 페이즈 전환
            if (bUseHpThreshold && HP <= iHpThresholdPhase2 && iPhase == 1)
            {
                iPhase = 2;
                if (bInterruptOnPhaseChange) StopAllSlots();
            }

            // 다음 슬롯 선택
            var slot = (iPhase == 1)
                ? PickNext(aPhase1, ePhase1Mode, ref iCurIdxP1, bagP1, aPhase1Weights)
                : PickNext(aPhase2, ePhase2Mode, ref iCurIdxP2, bagP2, aPhase2Weights);

            if (slot == null)
            {
                // 더 이상 슬롯이 없으면 종료(또는 대기)
                if ((iPhase == 1 && !bLoopPhase1) || (iPhase == 2 && !bLoopPhase2))
                    yield break;
                yield return null;
                continue;
            }

            // index 브리지 초기화
            iIndex = 0; iCmdCount = 0; iBrPhase = 0;

            // 슬롯 1회 실행
            yield return StartCoroutine(CoPlaySlotOnce(slot));

            if (HP <= 0) yield break;

            if (fGapBetweenSlots > 0f)
                yield return new WaitForSeconds(fGapBetweenSlots);
        }
    }

    IEnumerator CoPlaySlotOnce(PatternSlot s)
    {
        if (!s.IsValid()) yield break;

        // 1) 등장(활성화)
        s.gPattern.SetActive(true);

        // 2) 애니 트리거 1회
        PlayTriggersOnce(s.sTelegraphTrigger, s.sAttackTrigger, s.fTelegraphLead);

        // 3) 커맨드 윈도우(있으면)
        if (s.fOpenCmdWindowSec > 0f)
            yield return StartCoroutine(OpenCmdWindow(s.fOpenCmdWindowSec));

        // 4) Index 게이트 대기
        if (s.bWaitIndex1) yield return new WaitUntil(() => iIndex == 1);
        if (s.bWaitIndex2) yield return new WaitUntil(() => iIndex == 2);

        // 5) 자동 종료 or 자체 종료 대기
        if (s.fAutoDeactivateAfter > 0f)
        {
            yield return new WaitForSeconds(s.fAutoDeactivateAfter);
            if (s.gPattern) s.gPattern.SetActive(false);
        }
        else if (s.bWaitSelfOff)
        {
            // 외부/자체 스크립트가 꺼줄 때까지 대기
            yield return new WaitUntil(() => !s.gPattern.activeSelf);
        }

        // 6) Recover 트리거(선택)
        if (!string.IsNullOrEmpty(s.sRecoverTrigger) && aBoss != null)
        {
            aBoss.ResetTrigger(s.sRecoverTrigger);
            aBoss.SetTrigger(s.sRecoverTrigger);
        }

        // 7) 추가 대기
        if (s.fExtraWaitAfter > 0f)
            yield return new WaitForSeconds(s.fExtraWaitAfter);

        // 8) 마무리 정리
        CloseCmdWindow();
        if (s.bResetIndexAfter) iIndex = 0;
    }

    // ===========================
    // 트리거/커맨드 창 유틸
    // ===========================
    void PlayTriggersOnce(string telegraph, string attack, float lead)
    {
        if (aBoss == null) return;

        if (!string.IsNullOrEmpty(telegraph))
        {
            aBoss.ResetTrigger(telegraph);
            aBoss.SetTrigger(telegraph);
        }

        if (!string.IsNullOrEmpty(attack))
        {
            if (lead > 0f) StartCoroutine(CoDelayAttack(attack, lead));
            else { aBoss.ResetTrigger(attack); aBoss.SetTrigger(attack); }
        }
    }
    IEnumerator CoDelayAttack(string trig, float t)
    {
        yield return new WaitForSeconds(t);
        if (aBoss == null) yield break;
        aBoss.ResetTrigger(trig);
        aBoss.SetTrigger(trig);
    }

    IEnumerator OpenCmdWindow(float sec)
    {
        atkable = true;
        if (gCmdTimer) gCmdTimer.SetActive(true);
        yield return new WaitForSeconds(sec);
        CloseCmdWindow();
    }
    void CloseCmdWindow()
    {
        atkable = false;
        if (gCmdTimer) gCmdTimer.SetActive(false);
    }

    // ===========================
    // 선택 로직/도우미
    // ===========================
    PatternSlot PickNext(List<PatternSlot> list, SequenceMode mode, ref int iCur, List<int> bag, List<float> weights)
    {
        if (list == null || list.Count == 0) return null;

        // null 슬롯 제거
        for (int i = list.Count - 1; i >= 0; --i)
            if (list[i] == null || !list[i].IsValid())
                list.RemoveAt(i);

        if (list.Count == 0) return null;

        int idx = -1;
        switch (mode)
        {
            case SequenceMode.Sequential:
                idx = (iCur + 1) % list.Count; iCur = idx; break;

            case SequenceMode.Random:
                if (list.Count == 1) idx = 0;
                else
                {
                    do { idx = Random.Range(0, list.Count); }
                    while (idx == iCur);
                    iCur = idx;
                }
                break;

            case SequenceMode.Shuffle:
                if (bag.Count == 0)
                {
                    bag.AddRange(Enumerable.Range(0, list.Count));
                    // simple Fisher–Yates
                    for (int i = 0; i < bag.Count; i++)
                    {
                        int j = Random.Range(i, bag.Count);
                        (bag[i], bag[j]) = (bag[j], bag[i]);
                    }
                }
                idx = bag[0]; bag.RemoveAt(0); iCur = idx; break;

            case SequenceMode.Weighted:
                idx = PickWeightedIndex(weights, list.Count);
                if (idx < 0) idx = Random.Range(0, list.Count);
                iCur = idx; break;
        }
        return list[idx];
    }

    int PickWeightedIndex(List<float> w, int n)
    {
        if (w == null || w.Count == 0) return -1;
        if (w.Count < n) { while (w.Count < n) w.Add(1f); }
        else if (w.Count > n) { w.RemoveRange(n, w.Count - n); }

        float sum = 0f;
        for (int i = 0; i < n; i++) sum += Mathf.Max(0f, w[i]);
        if (sum <= 0f) return -1;

        float r = Random.value * sum, acc = 0f;
        for (int i = 0; i < n; i++)
        {
            acc += Mathf.Max(0f, w[i]);
            if (r <= acc) return i;
        }
        return n - 1;
    }

    void StopAllSlots()
    {
        // 활성화된 슬롯 오브젝트를 모두 끔
        foreach (var s in aPhase1) if (s.IsValid()) s.gPattern.SetActive(false);
        foreach (var s in aPhase2) if (s.IsValid()) s.gPattern.SetActive(false);
    }

    // ===========================
    // index 게이트 제어(외부에서 호출 가능)
    // ===========================
    public void SetIndex(int i) => iIndex = i;

    // 커맨드 시퀀스가 "성공"했을 때 외부(패턴/커맨드)에서 호출
    public void OnCommandSequenceSuccess(int chunksToLose = 1)
    {
        LoseChunks(chunksToLose);
    }

    // 필요하면 "실패" 신호도 받을 수 있게 훅만 둠
    public void OnCommandSequenceFail()
    {
        // 실패 연출/사운드/패널티 등 필요 시 여기서 처리
    }

    public void LoseChunks(int n)
    {
        curChunks = Mathf.Max(0, curChunks - Mathf.Abs(n));
        if (clampHpToChunks) HP = curChunks;
        UpdateHpUi();

        // 0칸 → 사망
        if (curChunks <= 0)
        {
            DoDeath();                        // ★ 사망 처리
            return;
        }

        // 절반 이하 진입 시 1회만 모션 출력 + Phase2 전환
        if (!bPhase2TriggeredOnce && autoPhase2OnHalf && curChunks <= Mathf.CeilToInt(maxChunks * 0.5f))
        {
            bPhase2TriggeredOnce = true;

            // 애니메이터 모션 (트리거명은 인스펙터에서 지정)
            if (aBoss && !string.IsNullOrEmpty(sPhase2EnterTrigger))
            {
                aBoss.ResetTrigger(sPhase2EnterTrigger);
                aBoss.SetTrigger(sPhase2EnterTrigger);
            }

            // 기존 플래그/옵션대로 페이즈2 진입
            ForcePhase2(bInterruptOnPhaseChange);
        }
    }

    void UpdateHpUi()
    {
        // 아이콘이 curChunks 개수만큼만 켜지고, 나머지는 꺼짐
    // (씬에서 배치된 아이콘 개수 >= maxChunks 권장)
    for (int i = 0; i < hpIcons.Count; i++)
    {
        if (!hpIcons[i]) continue;
        bool on = (i < curChunks);
        if (hpIcons[i].activeSelf != on) hpIcons[i].SetActive(on);
    }

    // (선택) 기존 텍스트도 업데이트
    if (thpNscrd) thpNscrd.text = $"HP:{curChunks}/{maxChunks}<br>S:{SCRD}";
    }

    public override void Attacked(int dmg)
    {
        // 숫자 데미지를 칸에 매핑하고 싶으면 이쪽으로도 들어오게
    if (clampHpToChunks) { LoseChunks(dmg); return; }
    base.Attacked(dmg);
    UpdateHpUi();
    }
    public override void Attacked(int dmg, string msg) => Attacked(dmg);

    void DoDeath()
    {
       if (bDead) return;  // 중복 방지
    bDead = true;

    atkable = false;    // 더 이상 공격 판정 안 받음

    if (aBoss && !string.IsNullOrEmpty(sDieTrigger))
    {
        aBoss.ResetTrigger(sDieTrigger);
        aBoss.SetTrigger(sDieTrigger);
    }

    OnDeath?.Invoke();
      // StartCoroutine(CoDeathOff());
    }

    IEnumerator CoDeathOff()
    {
        yield return new WaitForSeconds(1.0f); // 애니 길이에 맞춰 조정
        gameObject.SetActive(false);
    }


}
