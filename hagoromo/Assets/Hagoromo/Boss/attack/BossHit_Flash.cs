using UnityEngine;

public class BossHit_Flash : MonoBehaviour
{
    [Header("Hit Effect")]
    public GameObject gHitEffectPrefab; // 출력할 이펙트 (프리팹)

    [Header("Spawn Settings")]
    public Transform tSpawnPoint;  // 이펙트 위치(비워두면 자기 transform 사용)
    public float fDestroyAfter = 1f; // 자동 파괴 시간

    public void PlayFlash()
    {
        if (!gameObject.activeInHierarchy) return;
        if (gHitEffectPrefab == null) return;

        Transform spawnAt = tSpawnPoint ? tSpawnPoint : transform;

        GameObject go = Instantiate(gHitEffectPrefab, spawnAt.position, Quaternion.identity);
        Destroy(go, fDestroyAfter);
    }
}
