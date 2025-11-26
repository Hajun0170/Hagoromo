using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Projectile_Ranged : MonoBehaviour
{
    [Header("Damage Settings")]
    public int iDamage = 1;
    public LayerMask lmBoss;        // 보스 레이어
    public string sBossTag = "";    // 보스 태그 (비워두면 무시)

    [Header("VFX / FX")]
    public GameObject gHitVfx;      // 맞았을 때 이펙트

    private void Awake()
    {
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true; // 투사체는 트리거로
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
       

        // 레이어 체크
        if (lmBoss.value != 0 && (lmBoss.value & (1 << other.gameObject.layer)) == 0)
        {
            
            return;
        }

        // 태그 체크
        if (!string.IsNullOrEmpty(sBossTag) && !other.CompareTag(sBossTag))
        {
       
            return;
        }

        // BossUnified 찾기
        var boss = other.GetComponentInParent<BossUnified>();
        if (boss == null) boss = other.GetComponent<BossUnified>();

        if (boss == null)
        {
      
            return;
        }

  

        // 체력 감소
        boss.LoseChunks(Mathf.Max(1, iDamage));

        // 번쩍 효과
        var flash = boss.GetComponent<BossHit_Flash>();
        if (flash != null) flash.PlayFlash();

        // 히트 VFX 출력
        if (gHitVfx)
        {
            var go = Instantiate(gHitVfx, transform.position, Quaternion.identity);
            Destroy(go, 2f);
        }

        Destroy(gameObject);
    }
}
