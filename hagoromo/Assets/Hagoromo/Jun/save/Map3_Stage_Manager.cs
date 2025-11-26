using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class Map3_Stage_Manager : MonoBehaviour
{
    [Header("Scene Objects")]
    public List<GameObject> statueObjects;       // 석상 3개
    public GameObject jumpFeatherObject;         // 점프맵 깃털
    public GameObject evidenceObject;            // 증거

    [Header("Statue Feather Visual")]
    public GameObject gFeatherVisualPrefab;      // 석상에서 “던지는” 연출 프리팹(선택)
    public List<Transform> statueSpawnPoints;    // 석상별 스폰 위치(비면 석상 위치 사용)
    public float visualDestroyAfter = 1.5f;

    [Header("Events (Optional)")]
    public UnityEvent onFeatherChanged;
    public UnityEvent onEvidenceCollected;
    public UnityEvent onAllFeathersDone;

    void Start()
    {
        ApplySavedState();

         // 파일이 없던 첫 실행이면 바로 저장 파일 생성 (경고도 더 안 뜸)
    if (Map3Save.Instance.isDummy) Map3Save_Saver.Save();
    }

    public void SaveNow() => Map3Save_Saver.Save();

    public void ApplySavedState()
    {
        var s = Map3Save.Instance;

        // 석상: 이미 사용(true)이면 비활성
        for (int i = 0; i < statueObjects.Count; i++)
        {
            bool used = (i < s.statues.Length) ? s.statues[i] : false;
            if (statueObjects[i]) statueObjects[i].SetActive(!used);
        }

        // 점프맵 깃털: 이미 집었거나(또는 만땅)면 끔
        if (jumpFeatherObject)
            jumpFeatherObject.SetActive(!s.jumpFeatherPicked && s.feather < 4);

        // 증거
        if (evidenceObject)
            evidenceObject.SetActive(!s.evidence);

        // 이벤트
        onFeatherChanged?.Invoke();
        if (s.evidence) onEvidenceCollected?.Invoke();
        if (s.feather >= 4) onAllFeathersDone?.Invoke();
    }

    // ── 석상 사용: 즉시 깃털 +1 (최대 4), 연출 스폰, 저장 ──
    public void UseStatue(int index)
    {
        var s = Map3Save.Instance;
        if (index < 0 || index >= s.statues.Length) return;
        if (s.statues[index]) return;            // 이미 사용함
        if (s.feather >= 4)                      // 이미 만땅이면 그냥 석상만 소멸
        {
            MarkStatueConsumed(index);
            return;
        }

        // 소비 처리
        s.statues[index] = true;

        // 깃털 지급(+1, 클램프)
        s.feather = Mathf.Min(4, s.feather + 1);

        // 던지는 연출(선택)
        SpawnStatueFeatherFx(index);

        // 석상 비활성
        if (statueObjects != null && index < statueObjects.Count && statueObjects[index])
            statueObjects[index].SetActive(false);

        PersistAndReapply();
    }

    void MarkStatueConsumed(int index)
    {
        var s = Map3Save.Instance;
        s.statues[index] = true;

        if (statueObjects != null && index < statueObjects.Count && statueObjects[index])
            statueObjects[index].SetActive(false);

        PersistAndReapply();
    }

    void SpawnStatueFeatherFx(int index)
    {
        if (!gFeatherVisualPrefab) return;

        Transform spawnAt = null;
        if (statueSpawnPoints != null && index < statueSpawnPoints.Count)
            spawnAt = statueSpawnPoints[index];

        if (spawnAt == null && statueObjects != null && index < statueObjects.Count && statueObjects[index])
            spawnAt = statueObjects[index].transform;

        var go = Instantiate(gFeatherVisualPrefab, (spawnAt ? spawnAt.position : Vector3.zero), Quaternion.identity);
        if (visualDestroyAfter > 0f) Destroy(go, visualDestroyAfter);
    }

    // ── 점프맵 깃털: 접촉 즉시 1개 ──
    public void TryCollectJumpFeather()
    {
        var s = Map3Save.Instance;
        if (s.jumpFeatherPicked) return;

        if (s.feather < 4)
            s.feather = Mathf.Min(4, s.feather + 1);

        s.jumpFeatherPicked = true;
        if (jumpFeatherObject) jumpFeatherObject.SetActive(false);

        PersistAndReapply();
    }

    public void TryCollectEvidence()
    {
        var s = Map3Save.Instance;
        if (s.evidence) return;

        s.evidence = true;
        if (evidenceObject) evidenceObject.SetActive(false);

        Map3Save_Saver.Save();
        onEvidenceCollected?.Invoke();
    }

    void PersistAndReapply()
    {
        Map3Save_Saver.Save();
        onFeatherChanged?.Invoke();
        if (Map3Save.Instance.feather >= 4) onAllFeathersDone?.Invoke();
        ApplySavedState();
    }
}
