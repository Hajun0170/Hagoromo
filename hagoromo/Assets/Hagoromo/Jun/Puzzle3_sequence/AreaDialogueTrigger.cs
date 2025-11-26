// AreaDialogueTrigger.cs (동일)
using UnityEngine;

public class AreaDialogueTrigger : MonoBehaviour
{
    public int iSequanceNumber = 1;
    public bool bOnce = true;
    public bool bPersist = true;
    public string sPersistKey = "";

    SequenceManager_puzzle3 sm;
    bool bFired = false;

    void Awake()
    {
        sm = FindFirstObjectByType<SequenceManager_puzzle3>();
        if (string.IsNullOrEmpty(sPersistKey))
            sPersistKey = $"AreaSeq:{gameObject.scene.name}:{gameObject.name}:{iSequanceNumber}";

        if (bOnce && bPersist && PlayerPrefs.GetInt(sPersistKey, 0) == 1)
            bFired = true;
    }

    void OnTriggerEnter2D(Collider2D c)
    {
        if (!c.CompareTag("Player") || sm == null || bFired) return;
        sm.StartSequance(iSequanceNumber);

        if (bOnce)
        {
            bFired = true;
            if (bPersist) PlayerPrefs.SetInt(sPersistKey, 1);
        }
        Debug.Log($"[TRG] {name} fired seq={iSequanceNumber}");
    }
}
