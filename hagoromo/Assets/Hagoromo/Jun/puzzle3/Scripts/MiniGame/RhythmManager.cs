// RhythmZone.cs 기반 확장에 맞춘 RhythmManager.cs 개선 버전
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RhythmManager : MonoBehaviour
{
    public static RhythmManager Instance;

    public AudioSource asMusic;
    public GameObject goRhythmUI;
    public TextMeshProUGUI txtFeedback;
    public Transform tNoteSpawnPoint;
    public GameObject goNotePrefab;
    public float fBpm = 120f;
    public bool bUseMusic = true;
    public GameObject goPlayer;

    private List<GameObject> spawnedNotes = new List<GameObject>();
    private float fBeatTime;
    private bool bIsRhythmActive = false;
    private float fStartTime = 0f;
    private float fNextBeatTime = 0f;
    private RhythmZone currentZone;
    //private CameraZoom camZoom;


    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    void Start()
    {
        goRhythmUI.SetActive(false);
        //  camZoom = Camera.main.GetComponent<CameraZoom>();
    }

  public void StartRhythmMode(RhythmZone zone)
{
    currentZone = zone;
    bIsRhythmActive = true;
    goRhythmUI.SetActive(true);
    ClearAllNotes();

    if (goPlayer != null) goPlayer.GetComponent<Player_Move>().enabled = false;
    if (bUseMusic && asMusic != null) asMusic.Play(); else fStartTime = Time.time;

    currentZone.ResetZone();  // ★ 시작 때만 전체 리셋(발판 포함)
    SpawnNote();
}


    void Update()
    {
        if (!bIsRhythmActive) return;


     
    }

   void SpawnNote()
{
    if (!goNotePrefab || !tNoteSpawnPoint || currentZone == null) return;

    var goNote = Instantiate(goNotePrefab, tNoteSpawnPoint.position, Quaternion.identity, goRhythmUI.transform);
    goNote.tag = "Note";

    var noteComp = goNote.GetComponent<Note>();
    noteComp.Init(currentZone, currentZone.GetJudgeLineData(), currentZone.GetNoteDirection());

    spawnedNotes.Add(goNote);
}
    public void RemoveNote(GameObject note)
    {
        if (spawnedNotes.Contains(note))
            spawnedNotes.Remove(note);
    }

    void ClearAllNotes()
    {
        foreach (GameObject note in spawnedNotes)
        {
            if (note != null) Destroy(note);
        }
        spawnedNotes.Clear();
    }


    public void OnSuccess()
{
    if (currentZone == null) return;

    bool finished = currentZone.ActivateNextPlatform();
    if (finished)
    {
        Invoke(nameof(EndRhythmMode), 1.5f);
        currentZone.DeactivateZone();
    }
    else
    {
        // ★ 발판은 유지, 저지라인만 다시 보이게
        currentZone.ResetJudgeLines();
        SpawnNote();
    }
}

  public void OnFail()
{
    ClearAllNotes();
    currentZone?.ResetZone();
    SpawnNote(); // 즉시 재도전
}

    void HideUI()
    {
        goRhythmUI.SetActive(false);
    }

    public void ShowFeedback(string sText, Color cColor)
    {
        txtFeedback.text = sText;
        txtFeedback.color = cColor;
        CancelInvoke(nameof(ClearFeedback));
        Invoke(nameof(ClearFeedback), 2f);
    }

    void ClearFeedback()
    {
        txtFeedback.text = "";
    }

    void EndRhythmMode()
    {
        bIsRhythmActive = false;
        goRhythmUI.SetActive(false);
        //  camZoom?.ZoomIn();  //카메라 원래대로 >> 임시로 비활성화

        if (bUseMusic && asMusic != null)
            asMusic.Stop();

        ClearAllNotes();

        SetPlayerControl(true); // ✅ 추가: 성공 후 조작 가능하게
    }

    void SetPlayerControl(bool enabled)
    {
        if (goPlayer != null)
        {
            var command = goPlayer.GetComponent<Player_Move>(); //스크립트 기억.
            if (command != null) command.enabled = enabled;
        }
    }

    


}
