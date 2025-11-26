using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class Copy_Crawler_Atk3 : MonoBehaviour
{
    [Header("Projectile Prefab")]
    public GameObject gWebShot; // 프리팹 권장

    public enum RunLimit { ByCount, ByDuration }

    [Header("Run Mode")]
    public RunLimit runLimit = RunLimit.ByCount; // ByDuration이면 fireDuration 동안 발사
    public int   count        = 6;      // ByCount 모드 발사 개수
    public float fireDuration = 2f;     // ByDuration 모드 발사 유지 시간(초)

    [Header("Fire & Travel")]
    public float shotInterval   = 0.10f; // 발사 간격(초)
    public float fireRate       = 0f;    // 초당 발사수(>0이면 shotInterval 무시되고 1/firerate로 계산)
    public float radius         = 15f;   // 목표 반경
    public float travelTime     = 1f;    // 기본 이동 시간(초)
    public float projectileSpeed = 0f;   // 유닛/초(>0이면 거리/속도로 travelTime 자동계산)
    public bool  allowEdgeShot  = true;  // 남은 시간이 shotInterval보다 짧아도 한 발 더 쏠지

    [Header("Space / Parenting")]
    public bool useLocal = true;               // 로컬 좌표 이동
    public bool detachShotsFromParent = false; // 부모가 꺼져도 계속 날아가게
    public Transform shotsRoot;                // 분리 시 붙일 상위(null=월드)

    [Header("Lifecycle")]
    public bool waitTravelFinishOnEnd   = true; // 마지막 탄 도착까지 기다릴지
    public bool selfOffOnEnd            = true; // 패턴 종료 시 이 오브젝트 비활성화
    public bool keepShotsAliveOnDisable = false;// 패턴이 꺼질 때도 탄을 살려둘지
    public bool destroyOnEnd            = false;// 탄 이동 완료 시 즉시 삭제
    public bool destroyWhenDisabled     = false;// 탄이 비활성화되면(OnDisable) 삭제

    Coroutine co;
    readonly List<GameObject> spawned = new();

    void OnEnable()
    {
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(CoAttack());
    }

    void OnDisable()
    {
        if (co != null) { StopCoroutine(co); co = null; }

        if (!keepShotsAliveOnDisable)
        {
            for (int i = 0; i < spawned.Count; i++)
            {
                var obj = spawned[i];
                if (!obj) continue;
                LeanTween.cancel(obj);
                if (destroyOnEnd || destroyWhenDisabled) Destroy(obj);
                else obj.SetActive(false);
            }
        }
        spawned.Clear();
    }

    IEnumerator CoAttack()
    {
        if (!gWebShot)
        {
            Debug.LogWarning($"{name}: gWebShot prefab missing.");
            if (selfOffOnEnd) gameObject.SetActive(false);
            yield break;
        }

        float t0 = Time.time;
        int i = 0;
        float interval = (fireRate > 0f) ? 1f / fireRate : Mathf.Max(0f, shotInterval);

        while (true)
        {
            // 종료 조건
            if (runLimit == RunLimit.ByCount && i >= count) break;
            if (runLimit == RunLimit.ByDuration && Time.time - t0 >= fireDuration) break;

            SpawnShot(i);

            i++;

            // 다음 샷까지 대기
            if (runLimit == RunLimit.ByDuration)
            {
                float remaining = fireDuration - (Time.time - t0);
                if (remaining <= 0f) break;
                if (remaining < interval && !allowEdgeShot) break;
                yield return new WaitForSeconds(Mathf.Min(interval, remaining));
            }
            else
            {
                yield return new WaitForSeconds(interval);
            }
        }

        if (waitTravelFinishOnEnd)
        {
            // projectileSpeed를 사용하면 그에 맞춘 시간이 이미 적용됨
            float lastTime = EffectiveTravelTime(radius);
            if (lastTime > 0f) yield return new WaitForSeconds(lastTime);
        }

        if (selfOffOnEnd) gameObject.SetActive(false);
    }

    void SpawnShot(int i)
    {
        var obj = Instantiate(gWebShot);
        spawned.Add(obj);

        // 필요 시, 비활성화되면 삭제하는 보조 컴포넌트 부착
        if (destroyWhenDisabled && obj.GetComponent<DestroyOnDisable>() == null)
        {
            obj.AddComponent<DestroyOnDisable>(); // 아래에 정의
        }

        Vector3 offset = TargetOffset(i);
        float time = EffectiveTravelTime(offset.magnitude);

        if (detachShotsFromParent)
        {
            obj.transform.SetParent(shotsRoot, worldPositionStays: false);
            obj.transform.position = transform.position;
            LeanTween.move(obj, transform.position + offset, time)
                     .setOnComplete(() => FinishProjectile(obj));
        }
        else if (useLocal)
        {
            obj.transform.SetParent(transform, worldPositionStays: false);
            obj.transform.localPosition = Vector3.zero;
            LeanTween.moveLocal(obj, offset, time)
                     .setOnComplete(() => FinishProjectile(obj));
        }
        else
        {
            obj.transform.position = transform.position;
            LeanTween.move(obj, transform.position + offset, time)
                     .setOnComplete(() => FinishProjectile(obj));
        }
    }

    float EffectiveTravelTime(float distance)
    {
        if (projectileSpeed > 0f)
            return Mathf.Max(0.0001f, distance / projectileSpeed); // 속도 기준
        return Mathf.Max(0f, travelTime);                          // 고정 시간
    }

    Vector3 TargetOffset(int i)
    {
        // 반원(0~π) 아래 방향: (cos, -sin)
        float denom = Mathf.Max(1, (runLimit == RunLimit.ByCount ? count : Mathf.CeilToInt(fireDuration / Mathf.Max(0.0001f, (fireRate > 0 ? 1f/fireRate : shotInterval)))));
        float angle = (i + 1) / denom * Mathf.PI;
        return new Vector3(Mathf.Cos(angle), -Mathf.Sin(angle), 0f) * radius;
    }

    void FinishProjectile(GameObject obj)
    {
        if (!obj) return;
        if (destroyOnEnd) Destroy(obj);
        else obj.SetActive(false);
    }
}

/// 투사체가 비활성화될 때(어떤 이유로든) 자신을 삭제
public class DestroyOnDisable : MonoBehaviour
{
    void OnDisable()
    {
        // 이미 파괴 요청된 경우 중복 호출을 피하려면 null 체크 정도면 충분
        if (this != null && gameObject != null)
            Destroy(gameObject);
    }
}
