using UnityEngine;
[System.Serializable]
public class JudgeLineData
{
    public RectTransform judgeLine; // 이 라인의 UI
    public KeyCode key;             // 이 라인에서 눌러야 할 키
}

public enum JudgeSequenceMode { SinglePass, OneByOne }

public class RhythmZone : MonoBehaviour
{
    [Header("Judge Lines (경로 순서대로) + per-line Key")]
    public JudgeLineData[] judgeLines;

    [Header("설정")]
    public NoteDirection noteDirection = NoteDirection.LeftToRight;

    [Header("결과 액션")]
    public GameObject[] zonePlatforms;
    public GameObject wallToDisable;

    private bool bCompleted = false;
    private int iPlatformIndex = 0;

    // 처음/실패 시 호출: 진행 초기화 + 전 라인 표시
    public void ResetZone() // ← '진짜' 존 리셋: 발판까지 모두 초기화 (시작/실패 때만 호출)
{
    ShowAllLines();
    ResetAllPlatforms();    // ★ 남겨두고
    iPlatformIndex = 0;     // ★ 시작 시점엔 플랫폼 인덱스도 0으로
}

    public void ShowAllLines()
    {
        foreach (var jl in judgeLines)
            if (jl?.judgeLine) jl.judgeLine.gameObject.SetActive(true);
    }

    public void ResetJudgeLines() // ← 성공 후 다음 라운드용: 라인만 다시 보이기
{
    ShowAllLines();
}

    // 기존 ResetZone 안에 있던 발판 리셋을 메서드로 분리
    private void ResetAllPlatforms()
    {
        foreach (var go in zonePlatforms)
            if (go && go.TryGetComponent<PlatformRise>(out var pr)) pr.ResetPlatform();
    }

    // 특정 인덱스 라인 숨기기(성공 시 호출용)
    public void HideLineAt(int index)
    {
        if (index < 0 || index >= judgeLines.Length) return;
        var jl = judgeLines[index];
        if (jl?.judgeLine) jl.judgeLine.gameObject.SetActive(false);
    }

    public RectTransform[] GetJudgeLinesAsArray()
    {
        var arr = new RectTransform[judgeLines.Length];
        for (int i = 0; i < judgeLines.Length; i++)
            arr[i] = judgeLines[i]?.judgeLine;
        return arr;
    }

    public JudgeLineData[] GetJudgeLineData() => judgeLines;
    public NoteDirection GetNoteDirection() => noteDirection;

    public bool ActivateNextPlatform()
    {
        if (iPlatformIndex < zonePlatforms.Length)
        {
            if (zonePlatforms[iPlatformIndex].TryGetComponent<PlatformRise>(out var pr))
                pr.Rise();
            iPlatformIndex++;
        }
        return iPlatformIndex >= zonePlatforms.Length;
    }

    public void DeactivateZone()
    {
        bCompleted = true;
        if (wallToDisable) wallToDisable.SetActive(false);
        gameObject.SetActive(false);
    }

    public bool IsCompleted() => bCompleted;
}