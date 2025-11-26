// Note.cs 개선 버전: 방향성과 판정선 지원
using UnityEngine;

public enum NoteDirection
{
    LeftToRight,
    TopToBottom,
    RightToLeft,
    BottomToTop
}

public class Note : MonoBehaviour
{
    [SerializeField] float speed = 300f;
    [SerializeField] float judgeWindow = 30f; // 허용 거리
    [SerializeField] float passSlack  = 40f;  // 라인 지나침 허용 여유

    RectTransform rt;
    RhythmZone zone;
    JudgeLineData[] lines;   // 각 라인별 (RectTransform + Key)
    NoteDirection dir;
    int idx = 0;             // 현재 노트가 노리는 라인 인덱스
    bool terminated = false;    // 성공/실패 후 더 이상 갱신하지 않도록

    public void Init(RhythmZone z, JudgeLineData[] lineData, NoteDirection d)
    {
        zone = z;
        lines = lineData;
        dir = d;
        idx = 0;
         terminated = false;
    }

    void Awake() { rt = GetComponent<RectTransform>(); }

    void Update()
    {
        Move();
        HandleJudge();
        CheckPassMiss();
        CheckOutOfRange();
    }

    void Move()
    {
        Vector2 v = Vector2.zero;
        switch (dir)
        {
            case NoteDirection.LeftToRight: v = Vector2.right; break;
            case NoteDirection.RightToLeft: v = Vector2.left;  break;
            case NoteDirection.TopToBottom: v = Vector2.down;  break;
            case NoteDirection.BottomToTop: v = Vector2.up;    break;
        }
        rt.anchoredPosition += v * speed * Time.deltaTime;
    }

    void HandleJudge()
    {
        
        if (lines == null || lines.Length == 0) return;
         if (idx < 0 || idx >= lines.Length) return; // ★ 경계 체크

        var cur = lines[idx];
        if (cur == null || cur.judgeLine == null) return;

        if (Input.GetKeyDown(cur.key))
        {
            float dist = Vector2.Distance(rt.anchoredPosition, cur.judgeLine.anchoredPosition);
            if (dist <= judgeWindow)
            {
                // 현재 라인 성공 → 그 라인은 숨기고 다음 라인으로
                zone.HideLineAt(idx);

                idx++;
                RhythmManager.Instance.ShowFeedback("Great!", Color.yellow);

                if (idx >= lines.Length)
                {
                    // 마지막 라인까지 성공 → 성공 처리
                    RhythmManager.Instance.RemoveNote(gameObject);
                    RhythmManager.Instance.OnSuccess();
                    Destroy(gameObject);
                    TerminateSuccess();
                }
            }
            else
            {
                Miss("Miss");
            }
        }
    }

    void CheckPassMiss()
    {
        if (lines == null || lines.Length == 0) return;
        if (idx < 0 || idx >= lines.Length) return; // ★ 경계 체크

        var cur = lines[idx];
        if (cur == null || cur.judgeLine == null) return;

        bool passed = false;
        switch (dir)
        {
            case NoteDirection.LeftToRight: passed = rt.anchoredPosition.x > cur.judgeLine.anchoredPosition.x + passSlack; break;
            case NoteDirection.RightToLeft: passed = rt.anchoredPosition.x < cur.judgeLine.anchoredPosition.x - passSlack; break;
            case NoteDirection.TopToBottom: passed = rt.anchoredPosition.y < cur.judgeLine.anchoredPosition.y - passSlack; break;
            case NoteDirection.BottomToTop: passed = rt.anchoredPosition.y > cur.judgeLine.anchoredPosition.y + passSlack; break;
        }
        if (passed) Miss("Miss");
    }

    void CheckOutOfRange()
    {
        if (Mathf.Abs(rt.anchoredPosition.x) > 5000f || Mathf.Abs(rt.anchoredPosition.y) > 5000f)
            Miss("Miss");
    }

     void TerminateSuccess()
    {
        if (terminated) return;
        terminated = true;
        RhythmManager.Instance.RemoveNote(gameObject);
        RhythmManager.Instance.OnSuccess();
        Destroy(gameObject); // 실제 파괴는 프레임 끝 → terminated로 추가 호출 차단
    }

    void Miss(string reason)
    {   
         if (terminated) return;
        terminated = true;
        RhythmManager.Instance.ShowFeedback(reason, Color.red);
        RhythmManager.Instance.RemoveNote(gameObject);
        RhythmManager.Instance.OnFail();     // 매니저가 ResetZone()으로 전 라인 다시 보이게
        Destroy(gameObject);
    }
}