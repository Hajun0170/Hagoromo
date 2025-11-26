using UnityEngine;

public enum PickupDialogueAction
{
    ToastOnly,         // 토스트만 띄움 (현재 동작)
    StartSequence,     // 토스트 없이 바로 시퀀스 대사 시작
    ToastThenSequence  // 짧게 토스트 → 숨김 → 시퀀스 대사
}

public class ItemPickup_ToastOnly : MonoBehaviour
{
    [Header("표시용 이름 (토스트 텍스트)")]
    public string sItemName = "Item";

    [Header("반복/저장")]
    public bool bOnce = true;
    public bool bPersist = true;
    public float fToastSeconds = 1.2f;

    [Header("대사 호출 옵션")]
    public PickupDialogueAction onPickupAction = PickupDialogueAction.ToastOnly;
    public int iSequenceNumber = 4;  // 예) 사해 문서 대사 = 4
    [SerializeField] SequenceManager_puzzle3 seqManager; // 인스펙터 지정 권장

    string sKey => $"ItemGot:{gameObject.scene.name}:{gameObject.name}";

    void Awake()
    {
        if (bOnce && bPersist && PlayerPrefs.GetInt(sKey, 0) == 1)
            gameObject.SetActive(false);

        if (!seqManager) seqManager = FindFirstObjectByType<SequenceManager_puzzle3>();
    }

    void OnTriggerEnter2D(Collider2D c)
    {
        if (!c.CompareTag("Player")) return;

        switch (onPickupAction)
        {
            case PickupDialogueAction.ToastOnly:
                ShowToast(c.transform);
                break;

            case PickupDialogueAction.StartSequence:
                StartSequenceNow();
                break;

            case PickupDialogueAction.ToastThenSequence:
                ShowToast(c.transform, autoHide: true);
                // 토스트가 겹치지 않게 살짝 딜레이 후 시퀀스 시작
                LeanTween.delayedCall(fToastSeconds * 0.6f, StartSequenceNow);
                break;
        }

        if (bOnce)
        {
            if (bPersist) PlayerPrefs.SetInt(sKey, 1);
            Destroy(gameObject);
        }
    }

    void ShowToast(Transform tPlayer, bool autoHide = false)
    {
        if (Dialogue.Instance == null) return;

        var vPos = (Vector2)tPlayer.position + Vector2.up * 2f;
        Dialogue.Instance.ShowDialogueWithFace(vPos, $"+ {sItemName}", "ui");
        if (autoHide)
        {
            LeanTween.delayedCall(fToastSeconds, () =>
            {
                if (Dialogue.Instance != null) Dialogue.Instance.HideDialogue();
            });
        }
    }

    void StartSequenceNow()
    {
        if (!seqManager)
        {
            Debug.LogError("[ItemPickup] SequenceManager_puzzle3 not found.");
            return;
        }

        // 토스트를 방금 띄웠다면 겹치지 않게 숨겨둔다 (시퀀스가 새로 띄울 것)
        if (Dialogue.Instance != null) Dialogue.Instance.HideDialogue();

        seqManager.StartSequance(iSequenceNumber);
    }
}
