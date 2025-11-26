/*
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class BossManager : MonoBehaviour
{
    [Header("Boss / Mob (단일 소스)")]
    public Mob mBoss;                          // HP/atkable/UI는 Mob이 관리

    [Header("Phase 1 Patterns (비활성 시작)")]
    public List<Copy_Crawler_Pattern> aPhase1 = new List<Copy_Crawler_Pattern>();
    [Header("Phase 2 Patterns (비활성 시작)")]
    public List<Copy_Crawler_Pattern> aPhase2 = new List<Copy_Crawler_Pattern>();

    public enum SequenceMode { Sequential, Random, Shuffle, Weighted }

    [Header("Sequence / 반복 설정")]
    public SequenceMode ePhase1Mode = SequenceMode.Sequential;
    public SequenceMode ePhase2Mode = SequenceMode.Sequential;
    public bool bLoopPhase1 = true;           // 페이즈1 패턴 반복
    public bool bLoopPhase2 = true;           // 페이즈2 패턴 반복
    public float fGapBetweenPatterns = 0.2f;  // 패턴 사이 텀(초)

    [Header("Weighted (선택) - 길이는 패턴 수와 동일하게")]
    public List<float> aPhase1Weights = new List<float>();
    public List<float> aPhase2Weights = new List<float>();

    [Header("2페이즈 전환")]
    public bool bUseHpThreshold = true;
    public int iHpThresholdPhase2 = 50;       // HP <= 임계면 페이즈2
    public bool bInterruptOnPhaseChange = false; // true면 즉시 현 패턴 끊고 전환

    [Header("Command Bridge (옵션)")]
    public bool bForwardCommandToActivePattern = true; // 커맨드 딜을 활성 패턴에 전달
    public int iNeedIdx1 = 3;                 // (옵션) 여기서 index를 밀고 싶으면 사용
    public int iNeedIdx2 = 5;

    int iPhase = 1;                            // 1 or 2
    int iCurIdxP1 = -1, iCurIdxP2 = -1;        // 마지막 선택 인덱스
    List<int> bagP1 = new List<int>();         // 셔플 모드용
    List<int> bagP2 = new List<int>();

    int iCmdCount = 0;                         // 매니저에서 index 브리지 쓸 때
    int iBrPhase = 0;                          // 0->idx1 대기, 1->idx2 대기

    Coroutine coRun;

    void OnEnable()
    {
        // 안전: 시작 시 모든 패턴 비활성화
        foreach (var p in aPhase1.Where(x => x)) p.gameObject.SetActive(false);
        foreach (var p in aPhase2.Where(x => x)) p.gameObject.SetActive(false);

        iPhase = 1;
        iCurIdxP1 = iCurIdxP2 = -1;
        bagP1.Clear(); bagP2.Clear();
        iCmdCount = 0; iBrPhase = 0;

        coRun = StartCoroutine(CoRun());
    }

    void OnDisable()
    {
        if (coRun != null) { StopCoroutine(coRun); coRun = null; }
    }

    // ============ 런타임 제어 API ============

    public void AddPattern(Copy_Crawler_Pattern p, int iToPhase = 1, float fWeight = 1f)
    {
        if (p == null) return;
        p.gameObject.SetActive(false);
        if (iToPhase == 1)
        {
            aPhase1.Add(p);
            aPhase1Weights.Add(Mathf.Max(0f, fWeight));
        }
        else
        {
            aPhase2.Add(p);
            aPhase2Weights.Add(Mathf.Max(0f, fWeight));
        }
    }

    public void RemovePattern(Copy_Crawler_Pattern p)
    {
        if (p == null) return;
        int idx = aPhase1.IndexOf(p);
        if (idx >= 0) { aPhase1.RemoveAt(idx); if (idx < aPhase1Weights.Count) aPhase1Weights.RemoveAt(idx); return; }
        idx = aPhase2.IndexOf(p);
        if (idx >= 0) { aPhase2.RemoveAt(idx); if (idx < aPhase2Weights.Count) aPhase2Weights.RemoveAt(idx); }
    }

    public void ForcePhase2(bool bInterrupt = false)
    {
        if (iPhase == 2) return;
        bInterruptOnPhaseChange = bInterrupt;
        iPhase = 2;
        // 인터럽트면 현재 활성 패턴을 바로 끊는다
        if (bInterruptOnPhaseChange)
        {
            var cur = GetActivePattern();
            if (cur) cur.gameObject.SetActive(false);
        }
    }

    public void TryCommandHit(int dmg = 1)
    {
        if (mBoss == null || !mBoss.atkable) return;

        // HP/UI 갱신은 Mob이 담당
        mBoss.Attacked(dmg);

        // 활성 패턴에 전달(선호)
        if (bForwardCommandToActivePattern)
        {
            var p = GetActivePattern();
            if (p) p.TryCommandHit(0); // 패턴 내부에서 index 브리지/HP 처리 시 dmg=0로 넘겨도 됨
        }
        else
        {
            // 매니저에서 index 브리지까지 처리하고 싶을 때
            var p = GetActivePattern();
            if (!p) return;
            iCmdCount++;
            if (iBrPhase == 0 && iCmdCount >= iNeedIdx1) { p.SetIndex(1); iBrPhase = 1; iCmdCount = 0; }
            else if (iBrPhase == 1 && iCmdCount >= iNeedIdx2) { p.SetIndex(2); iBrPhase = 2; iCmdCount = 0; }
        }
    }

    // ============ 메인 루프 ============

    IEnumerator CoRun()
    {
        while (true)
        {
            // 페이즈 전환 조건(HP 기준)
            if (bUseHpThreshold && mBoss != null && mBoss.HP <= iHpThresholdPhase2 && iPhase == 1)
            {
                iPhase = 2;
                if (bInterruptOnPhaseChange)
                {
                    var cur = GetActivePattern();
                    if (cur) cur.gameObject.SetActive(false);
                }
            }

            // 현재 페이즈에서 다음 패턴 선택
            Copy_Crawler_Pattern pat = (iPhase == 1) ? PickNext(aPhase1, ePhase1Mode, ref iCurIdxP1, bagP1, aPhase1Weights)
                                                      : PickNext(aPhase2, ePhase2Mode, ref iCurIdxP2, bagP2, aPhase2Weights);

            // 더 이상 선택할 패턴이 없으면 루프 종료(혹은 다음 페이즈 대기)
            if (!pat)
            {
                if (iPhase == 1 && bUseHpThreshold && mBoss != null && mBoss.HP > iHpThresholdPhase2 && !bLoopPhase1)
                    yield break; // 페이즈1 non-loop에서 더 없음
                if (iPhase == 2 && !bLoopPhase2)
                    yield break; // 페이즈2 non-loop에서 더 없음

                yield return null;
                continue;
            }

            // 브리지 카운터 초기화(매니저가 index를 미는 경우)
            iCmdCount = 0; iBrPhase = 0;

            // 패턴 1회 실행(켜기)
            pat.gameObject.SetActive(true);

            // 끝날 때까지 대기(자기 비활성 시 종료)
            while (pat.gameObject.activeSelf)
            {
                // 중간에 페이즈 전환 트리거되면 인터럽트 옵션대로 처리
                if (bUseHpThreshold && mBoss != null && mBoss.HP <= iHpThresholdPhase2 && iPhase == 1)
                {
                    iPhase = 2;
                    if (bInterruptOnPhaseChange)
                    {
                        pat.gameObject.SetActive(false);
                        break;
                    }
                }
                yield return null;
            }

            // HP 0이면 종료
            if (mBoss != null && mBoss.HP <= 0) yield break;

            // 다음 패턴까지 텀
            if (fGapBetweenPatterns > 0f)
                yield return new WaitForSeconds(fGapBetweenPatterns);
        }
    }

    // ============ 선택 로직 ============

    Copy_Crawler_Pattern PickNext(List<Copy_Crawler_Pattern> list, SequenceMode mode, ref int iCurIdx, List<int> bag, List<float> weights)
    {
        if (list == null || list.Count == 0) return null;

        // 리스트 정리(null 제거)
        for (int i = list.Count - 1; i >= 0; --i)
            if (list[i] == null) { list.RemoveAt(i); if (weights != null && i < weights.Count) weights.RemoveAt(i); }

        if (list.Count == 0) return null;

        int idx = -1;

        switch (mode)
        {
            case SequenceMode.Sequential:
                idx = (iCurIdx + 1) % list.Count;
                iCurIdx = idx;
                break;

            case SequenceMode.Random:
                if (list.Count == 1) idx = 0;
                else
                {
                    do { idx = Random.Range(0, list.Count); }
                    while (idx == iCurIdx && list.Count > 1);
                    iCurIdx = idx;
                }
                break;

            case SequenceMode.Shuffle:
                if (bag.Count == 0)
                {
                    bag.AddRange(Enumerable.Range(0, list.Count));
                    // 단순 셔플
                    for (int i = 0; i < bag.Count; i++)
                    {
                        int j = Random.Range(i, bag.Count);
                        (bag[i], bag[j]) = (bag[j], bag[i]);
                    }
                }
                idx = bag[0];
                bag.RemoveAt(0);
                iCurIdx = idx;
                break;

            case SequenceMode.Weighted:
                idx = PickWeightedIndex(weights, list.Count);
                if (idx < 0) idx = Random.Range(0, list.Count);
                iCurIdx = idx;
                break;
        }

        return list[idx];
    }

    int PickWeightedIndex(List<float> w, int n)
    {
        if (w == null || w.Count == 0) return -1;
        // 길이를 n에 맞춤
        if (w.Count < n) { while (w.Count < n) w.Add(1f); }
        else if (w.Count > n) { w.RemoveRange(n, w.Count - n); }

        float sum = 0f;
        for (int i = 0; i < n; i++) sum += Mathf.Max(0f, w[i]);
        if (sum <= 0f) return -1;

        float r = Random.value * sum;
        float acc = 0f;
        for (int i = 0; i < n; i++)
        {
            acc += Mathf.Max(0f, w[i]);
            if (r <= acc) return i;
        }
        return n - 1;
    }

    // 현재 활성 패턴 찾기(가장 먼저 발견되는 것)
    Copy_Crawler_Pattern GetActivePattern()
    {
        foreach (var p in aPhase1) if (p && p.gameObject.activeSelf) return p;
        foreach (var p in aPhase2) if (p && p.gameObject.activeSelf) return p;
        return null;
    }
}
*/