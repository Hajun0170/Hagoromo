using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
public class AttackAnimOneShot : MonoBehaviour
{
    [Header("Animator")]
    public Animator aBoss;                                 // 비워두면 부모에서 자동 탐색
    [Tooltip("이 오브젝트가 활성화되면 먼저 쏠 Telegraph 트리거(선택)")]
    public string sTelegraphTrigger = "Telegraph";
    [Tooltip("Telegraph 후 Attack까지의 리드 타임(초). 0이면 즉시 Attack")]
    public float fTelegraphLead = 0f;

    [Header("Attack / Recover Triggers")]
    [Tooltip("활성화 시 1회 쏠 Attack 트리거(필수)")]
    public string sAttackTrigger = "Atk_Claw";
    [Tooltip("비활성화 시(연출 종료 시) 쏠 Recover 트리거(선택)")]
    public string sRecoverTrigger = "Recover";
    public bool bPlayRecoverOnDisable = true;

    [Header("One-shot Option")]
    [Tooltip("오브젝트가 여러 번 켜져도 평생 1회만 트리거를 쏠지 여부")]
    public bool bOnlyOnceLifetime = false;

    bool bPlayedOnce = false;      // 평생 1회 제어용
    bool bFiredThisEnable = false; // 이번 활성화 동안 중복 방지

    void Awake()
    {
        if (aBoss == null) aBoss = GetComponentInParent<Animator>();
        if (aBoss == null) Debug.LogWarning($"{name}: Animator not found.");
    }

    void OnEnable()
    {
        bFiredThisEnable = false;

        if (bOnlyOnceLifetime && bPlayedOnce) return; // 평생 1회 제한

        if (aBoss == null || string.IsNullOrEmpty(sAttackTrigger)) return;

        // 상승엣지에서 단 1회만
        if (!bFiredThisEnable)
        {
            bFiredThisEnable = true;
            bPlayedOnce = true;

            // Telegraph → Attack
            if (!string.IsNullOrEmpty(sTelegraphTrigger))
            {
                aBoss.ResetTrigger(sTelegraphTrigger);
                aBoss.SetTrigger(sTelegraphTrigger);
            }

            if (fTelegraphLead > 0f)
                StartCoroutine(CoDelayAttack(fTelegraphLead));
            else
            {
                aBoss.ResetTrigger(sAttackTrigger);
                aBoss.SetTrigger(sAttackTrigger);
            }
        }
    }

    void OnDisable()
    {
        // 내려갈 때 Recover 한 번(선택)
        if (bPlayRecoverOnDisable && aBoss != null && !string.IsNullOrEmpty(sRecoverTrigger))
        {
            aBoss.ResetTrigger(sRecoverTrigger);
            aBoss.SetTrigger(sRecoverTrigger);
        }
    }

    IEnumerator CoDelayAttack(float t)
    {
        yield return new WaitForSeconds(t);
        if (aBoss == null) yield break;
        aBoss.ResetTrigger(sAttackTrigger);
        aBoss.SetTrigger(sAttackTrigger);
    }
}
