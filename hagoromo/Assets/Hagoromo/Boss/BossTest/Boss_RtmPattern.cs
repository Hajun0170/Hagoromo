using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro; // TextMeshPro 사용 시
public class Boss_RtmPattern : MonoBehaviour
{
    public Transform tParent;
    public List<int> patterns = new List<int>(); // 0:up 1:right 2:down 3:left
    public float dt = 1f;
    public UnityEvent sucd_events, fail_events;
    public TextMeshProUGUI tmpResult;  // TMP
    // 내부 상태
    List<GameObject> ptnObjs = new List<GameObject>();
    int i = -1;            // -3:종료/대기, -2:대기→시작신호, >=0:진행중
    float time = 0f;

    // -------- 라이프사이클 --------
    void Start()
    {
        EnsurePool(patterns.Count);
        DeactivateAll();
        i = -3; // 시작 직후엔 대기 상태
    }

    void Update()
    {
        if (patterns == null || patterns.Count == 0) return;
        if (i == -2) { i = 0; time = Time.time; } // 시작신호 수신

        for (int j = 0; j < patterns.Count; j++)
        {
            if (i != j) continue;
            int state = 0; // 1:활성화, 2:입력성공
            float gap = Time.time - time;

            // 타임아웃(이전 스텝에서 2*dt 초과)
            if (i > 0 && gap > 2 * dt)
            {
                FailAndStop();
                break;
            }

            // 이번 스텝의 활성 구간
            if (i == 0 || (i > 0 && (gap >= dt && gap <= 2 * dt)))
            {
                state = 1;
                ptnObjs[i].SetActive(true);

                bool input = false;
                switch (patterns[i])
                {
                    case 0: input = Input.GetKey(KeyCode.A); break;
                    case 1: input = Input.GetKey(KeyCode.S); break;
                    case 2: input = Input.GetKey(KeyCode.W); break;
                    case 3: input = Input.GetKey(KeyCode.D); break;
                }
                if (input) state = 2;
            }

            if (state == 1)
            {
                string s = null;
                switch (patterns[i])
                {
                    case 0: s = "left_unfill"; break;
                    case 1: s = "down_unfill"; break;
                    case 2: s = "up_unfill"; break;
                    case 3: s = "right_unfill"; break;
                }
                ptnObjs[i].GetComponent<SpriteRenderer>().sprite =
                    LabelData.Instance.GetValue(s).sprite;
            }

            if (state == 2)
            {
                string s = null;
                switch (patterns[i])
                {
                    case 0: s = "left_fill"; break;
                    case 1: s = "down_fill"; break;
                    case 2: s = "up_fill"; break;
                    case 3: s = "right_fill"; break;
                }
                ptnObjs[i].GetComponent<SpriteRenderer>().sprite =
                    LabelData.Instance.GetValue(s).sprite;

                if (i == patterns.Count - 1)
                {
                    // 성공 종료
                    sucd_events?.Invoke();
                    StopAndWait();
                }
                else
                {
                    // 다음 스텝 준비
                    i++;
                    time = Time.time;
                }
            }
        }
    }

    // -------- 공개 API(외부에서 호출) --------
    public void GetEnemy() => i = -2; // 기존 호환(시작 신호)

    public void StartPattern(bool bShuffle = false)
    {
        // 재시작 안전화
        ResetPattern();
        if (bShuffle) ShuffleInPlace(patterns);

        EnsurePool(patterns.Count);
        LayoutIcons();
        i = -2; // 시작 신호 대기 → 다음 Update에서 0으로 진입
    }

    public void ResetPattern()
    {
        // 내부 상태/타이머 초기화
        i = -3;
        time = 0f;

        // 아이콘/스프라이트/활성 리셋
        DeactivateAll();
        LayoutIcons(true);
    }

    public void SetPatterns(List<int> lNew, bool bShuffle = false)
    {
        if (lNew == null || lNew.Count == 0) { patterns.Clear(); ResetPattern(); return; }
        patterns = new List<int>(lNew);
        StartPattern(bShuffle);
    }

    public void StopAndWait()
    {
        i = -3;
        DeactivateAll();
    }

    // -------- 내부 유틸 --------
    void FailAndStop()
    {
        fail_events?.Invoke();
        StopAndWait();
    }

    void EnsurePool(int n)
    {
        // 부족분 생성
        while (ptnObjs.Count < n)
        {
            var obj = Instantiate(LabelData.Instance.GetValue("ptn_obj").gobject, tParent);
            ptnObjs.Add(obj);
        }
        // 초과분은 일단 숨김(재사용 대비)
        for (int k = 0; k < ptnObjs.Count; k++)
            ptnObjs[k].SetActive(k < n ? false : false);
    }

    void DeactivateAll()
    {
        foreach (var go in ptnObjs)
            if (go) go.SetActive(false);
    }

    void LayoutIcons(bool bResetSprite = false)
    {
        // tParent 기준 x축으로 1칸씩 배치(기존 로직 유지)
        for (int idx = 0; idx < patterns.Count; idx++)
        {
            var go = ptnObjs[idx];
            go.transform.position = tParent.position + new Vector3(idx, 0, 0);
            go.SetActive(false);

            if (bResetSprite)
            {
                // 기본 unfill로 맞춰두기(패턴 값에 맞춰 아이콘 모양만 세팅)
                string s = null;
                switch (patterns[idx])
                {
                    case 0: s = "left_unfill"; break;
                    case 1: s = "down_unfill"; break;
                    case 2: s = "up_unfill"; break;
                    case 3: s = "right_unfill"; break;
                }
                if (!string.IsNullOrEmpty(s))
                {
                    var sr = go.GetComponent<SpriteRenderer>();
                    if (sr) sr.sprite = LabelData.Instance.GetValue(s).sprite;
                }
            }
        }
        // 남는 풀 오브젝트는 숨김
        for (int idx = patterns.Count; idx < ptnObjs.Count; idx++)
            ptnObjs[idx].SetActive(false);
    }

    // Fisher–Yates
    void ShuffleInPlace(List<int> l)
    {
        for (int a = l.Count - 1; a > 0; a--)
        {
            int b = Random.Range(0, a + 1);
            (l[a], l[b]) = (l[b], l[a]);
        }
    }

    void SuccessAndStop()
    {
        sucd_events?.Invoke();
        ShowResult("SUCCESS!");
        StopAndWait();
    }
    
     void ShowResult(string s)
    {
        if (tmpResult)
        {
            tmpResult.gameObject.SetActive(true);
            tmpResult.text = s;
            CancelInvoke(nameof(HideResult));
            Invoke(nameof(HideResult), 2f); // 2초 뒤 자동 숨김
        }
    }

    void HideResult()
    {
        if (tmpResult) tmpResult.gameObject.SetActive(false);
    }
}
