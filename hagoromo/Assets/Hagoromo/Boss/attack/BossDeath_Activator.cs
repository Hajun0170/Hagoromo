using UnityEngine;
using UnityEngine.Events;

public class BossDeath_Activator : MonoBehaviour
{
    public BossUnified bBoss;
    public GameObject gToActivate;

    void Awake()
    {
        // 런타임 자동 연결(인스펙터에서 BossUnified.OnDeath에 Activate를 수동 연결해도 OK)
        if (bBoss != null)
            bBoss.OnDeath.AddListener(Activate);
    }

    public void Activate()
    {
        if (gToActivate) gToActivate.SetActive(true);
    }
}
