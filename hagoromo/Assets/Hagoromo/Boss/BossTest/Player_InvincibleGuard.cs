using System.Collections.Generic;
using UnityEngine;

public class Player_InvincibleGuard : MonoBehaviour
{
    [Header("Invincible Settings")]
    public float fInvincibleTime = 2f;
    public float fFlashInterval = 0.15f;

    [Header("Visual Root (분리된 부모 대응)")]
    public Transform tVisualRoot; // 비워두면 this 기준. 시각적인 오브젝트의 공통 부모를 넣어줘.

    [Header("Flash Mode")]
    public bool bUseColorFlash = true;     // true: 색상/알파로 깜빡임, false: enabled 토글
    public Color cFlash = new Color(1,1,1,0.15f); // 살짝 투명하게

    [Header("피격 자체 차단(선택)")]
    public bool bSwapLayerDuringInv = true;
    public string sLayerNormal = "Player";
    public string sLayerInvincible = "PlayerInvincible";
    public bool bDisableHurtboxes = false;
    public List<Collider2D> lHurtboxes = new List<Collider2D>();

    // 내부
    bool bInvincible = false;
    int iHpLast, iHpFloor;
    int _layerNormal = -1, _layerInv = -1;

    List<SpriteRenderer> _renders = new List<SpriteRenderer>();
    List<Color> _origColors = new List<Color>();

    void Awake()
    {
        iHpLast = MyData.Instance.hp;
        iHpFloor = iHpLast;

        if (tVisualRoot == null) tVisualRoot = transform;
        CollectRenderers();

        if (bDisableHurtboxes && lHurtboxes.Count == 0)
            lHurtboxes.AddRange(GetComponentsInChildren<Collider2D>(true));

        _layerNormal = LayerMask.NameToLayer(sLayerNormal);
        _layerInv    = LayerMask.NameToLayer(sLayerInvincible);
        if (_layerNormal < 0) _layerNormal = gameObject.layer;
    }

    void OnEnable()
    {
        bInvincible = false;
        iHpLast = MyData.Instance.hp;
        iHpFloor = iHpLast;
        ForceRestore(); // 항상 깨끗한 상태에서 시작
        if (bSwapLayerDuringInv) SetLayerRecursively(_layerNormal);
        if (bDisableHurtboxes) SetHurtboxes(true);
    }

    void OnDisable()
    {
        // 어떤 이유로든 비활성 시 항상 원복
        ForceRestore();
        if (bSwapLayerDuringInv) SetLayerRecursively(_layerNormal);
        if (bDisableHurtboxes) SetHurtboxes(true);
        bInvincible = false;
    }

    void Update()
    {
        int cur = MyData.Instance.hp;
        if (cur <= 0) { iHpLast = cur; return; }

        if (!bInvincible)
        {
            if (cur < iHpLast)
            {
                iHpFloor = cur; // 첫 감소 허용
                StartCoroutine(CoInvincible());
            }
        }
        else
        {
            if (cur < iHpFloor)
            {
                MyData.Instance.hp = iHpFloor; // 추가 피해 롤백
                cur = iHpFloor;
            }
        }
        iHpLast = cur;
    }

    System.Collections.IEnumerator CoInvincible()
    {
        if (bInvincible) yield break;
        bInvincible = true;

        if (bSwapLayerDuringInv && _layerInv >= 0) SetLayerRecursively(_layerInv);
        if (bDisableHurtboxes) SetHurtboxes(false);

        float t = 0f;
        bool flip = false;

        try
        {
            while (t < fInvincibleTime)
            {
                flip = !flip;
                ApplyFlash(flip);
                yield return new WaitForSecondsRealtime(fFlashInterval); // 타임스케일 무시
                t += fFlashInterval;

                if (MyData.Instance.hp <= 0) yield break; // 사망 시 즉시 종료
            }
        }
        finally
        {
            // 무조건 원복
            ForceRestore();
            if (bDisableHurtboxes) SetHurtboxes(true);
            if (bSwapLayerDuringInv && _layerNormal >= 0) SetLayerRecursively(_layerNormal);

            bInvincible = false;
            iHpLast  = MyData.Instance.hp;
            iHpFloor = iHpLast;
        }
    }

    // ---------- 시각 처리 ----------
    void CollectRenderers()
    {
        _renders.Clear();
        _origColors.Clear();

        if (tVisualRoot == null) tVisualRoot = transform;
        tVisualRoot.GetComponentsInChildren(true, _renders);

        for (int i = 0; i < _renders.Count; i++)
            _origColors.Add(_renders[i] ? _renders[i].color : Color.white);
    }

    void ApplyFlash(bool flashOn)
    {
        if (bUseColorFlash)
        {
            // 색상/알파로 깜빡임 → Animator가 enabled를 건드려도 안전
            for (int i = 0; i < _renders.Count; i++)
                if (_renders[i]) _renders[i].color = flashOn ? cFlash : _origColors[i];
        }
        else
        {
            // enabled 토글 방식 (권장 X, 필요 시 사용)
            for (int i = 0; i < _renders.Count; i++)
                if (_renders[i]) _renders[i].enabled = !flashOn;
        }
    }

    public void ForceRestore()
    {
        // 원래 색/활성으로 복구 (무조건 호출 가능)
        for (int i = 0; i < _renders.Count; i++)
            if (_renders[i])
            {
                _renders[i].color = (i < _origColors.Count) ? _origColors[i] : Color.white;
                _renders[i].enabled = true;
            }
    }

    // ---------- 피격 차단 ----------
    void SetHurtboxes(bool on)
    {
        for (int i = 0; i < lHurtboxes.Count; i++)
            if (lHurtboxes[i]) lHurtboxes[i].enabled = on;
    }

    void SetLayerRecursively(int layer)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;
        if (tVisualRoot && tVisualRoot != transform)
            foreach (Transform t in tVisualRoot.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = layer;
    }
}
