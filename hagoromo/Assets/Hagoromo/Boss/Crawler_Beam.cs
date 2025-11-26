using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class Crawler_Beam : MonoBehaviour
{
    [Header("== Telegraph (optional) ==")]
    public Renderer colorTarget;
    public Color telegraphColor = Color.red;
    public float telegraphBlinkTime = 0.1f;
    public int telegraphBlinkCount = 0;

    [Header("== Fire & Target ==")]
    public Transform firePoint;
    public Transform target;
    public Vector3 manualTargetPos;
    public bool useTargetTransform = true;

    [Header("== Web Projectile (Parabola) ==")]
    public GameObject webProjectilePrefab;
    public float travelTime = 0.8f;
    public float arcHeight = 2.5f;
    public AnimationCurve arcCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("== Impact ==")]
    public float postImpactDelay = 0.6f;
    public bool showWarnOnImpact = true;

    [Header("== Warn Area ==")]
    public GameObject gWarnArea;
    public float warnFadeIn = 0.15f;
    public float warnHold = 0.35f;
    public float warnFadeOut = 0.12f;
    public bool warnScaleUp = true;
    public Vector3 warnTargetScale = Vector3.one;
    public float warnScaleTime = 0.20f;

    [Header("== Vertical Laser ==")]
    public GameObject laserGraphicPrefab;
    public GameObject laserHitboxPrefab;
    public float laserHoldTime = 1.0f;

    [Header("== Multi Shot ==")]
    [Range(1, 5)] public int shotCount = 3;
    public float shotInterval = 0.25f;
    public float angleSpreadDeg = 12f;
    public bool evenSpread = true;
    public float arcHeightJitter = 0.3f;

    [Header("== Lifecycle ==")]
    public float preDelay = 0f;
    public bool selfOffOnEnd = true;
    public bool destroyRuntimeMaterialOnDisable = false;

    [Header("== Laser FX ==")]
    public bool  laserFadeIn = true;
    public float laserFadeInTime = 0.08f;
    public bool  laserFlicker = true;
    public float laserFlickerFreq = 40f;
    [Range(0f, 1f)] public float laserFlickerIntensity = 0.25f;
    public bool  laserFadeOut = true;
    public float laserFadeOutTime = 0.12f;
    public bool  laserUseEmission = true;

    [Header("== Laser Spawn Tuning ==")]
    [SerializeField] Vector3 laserSpawnOffset = Vector3.zero;
    [SerializeField] float   forceZ = 0f;
    [SerializeField] string  laserSortingLayer = "";
    [SerializeField] int     laserSortingOrder = 0;
    [SerializeField] float   laserInitialScaleY = 0f;  // 0에서 위로만 굵어지게
    [SerializeField] float   laserGrowTime = 0.12f;

    // == internal ==
    Coroutine co;
    Color baseColor;
    Material runtimeMat;

    List<SpriteRenderer> warnSprites = new List<SpriteRenderer>();
    CanvasGroup warnCanvas;
    Vector3 warnInitialScale;

    // === add: 상태 카운터 ===
    int  _pendingLasers = 0;  // 진행중 레이저 개수
    bool _isFiring      = false; // 샷 루프 진행중 여부

    void OnEnable()
    {
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(CoWebStrike());
    }

    void OnDisable()
    {
        if (co != null) { StopCoroutine(co); co = null; }

        LeanTween.cancel(gameObject);
        if (gWarnArea) LeanTween.cancel(gWarnArea);

        TryRestoreBaseColor();

        if (gWarnArea)
        {
            SetWarnAlpha(0f);
            if (warnScaleUp) gWarnArea.transform.localScale = warnInitialScale;
            gWarnArea.SetActive(false);
        }

        if (destroyRuntimeMaterialOnDisable && runtimeMat != null)
        {
            Destroy(runtimeMat);
            runtimeMat = null;
        }
    }

    IEnumerator CoWebStrike()
    {
        CacheColorTargetAndBase();
        CacheWarnArea();

        if (preDelay > 0f) yield return new WaitForSeconds(preDelay);

        // Telegraph 깜빡임
        for (int i = 0; i < Mathf.Max(0, telegraphBlinkCount); i++)
        {
            SetColor(telegraphColor);
            yield return new WaitForSeconds(Mathf.Max(0f, telegraphBlinkTime));
            SetColor(baseColor);
            yield return new WaitForSeconds(Mathf.Max(0f, telegraphBlinkTime));
        }

        // 연속 발사
        int shots = Mathf.Clamp(shotCount, 1, 5);

        Vector3 startBase = firePoint ? firePoint.position : transform.position;
        float half = angleSpreadDeg * 0.5f;

        _isFiring = true;  // ← 시작 표시

        for (int i = 0; i < shots; i++)
        {
            // 매 샷마다 최신 위치로 조준
            Vector3 currentTarget = (useTargetTransform && target) ? target.position : manualTargetPos;
            float currentDist = Vector3.Distance(startBase, currentTarget);

            float deg = 0f;
            if (shots > 1 && angleSpreadDeg > 0.01f)
            {
                if (evenSpread)
                {
                    float t = i / (float)(shots - 1);
                    deg = Mathf.Lerp(-half, +half, t);
                }
                else deg = Random.Range(-half, +half);
            }

            Vector3 dir    = (currentTarget - startBase).normalized;
            Vector3 dirRot = Rotate2D(dir, deg);
            Vector3 shotEnd = startBase + dirRot * Mathf.Max(0.001f, currentDist);

            float thisArc = Mathf.Max(0f, arcHeight + Random.Range(-arcHeightJitter, +arcHeightJitter));

            // 포물선(끝나면 투사체는 자체 낙하 모드로 전환)
            yield return StartCoroutine(CoMoveWebArc(startBase, shotEnd, travelTime, thisArc));

            if (i < shots - 1 && shotInterval > 0f)
                yield return new WaitForSeconds(shotInterval);
        }

        _isFiring = false; // ← 종료 표시
        SetColor(baseColor);
        TrySelfOff();      // ← 조건부로만 끄기
    }

    // == WebProjectile 포물선 이동 ==
    IEnumerator CoMoveWebArc(Vector3 start, Vector3 end, float time, float height)
    {
        GameObject web = null;
        if (webProjectilePrefab)
            web = Instantiate(webProjectilePrefab, start, Quaternion.identity);

        WebProjectile proj = web ? web.GetComponent<WebProjectile>() : null;
        if (proj != null)
        {
            // 충돌 지점 콜백 → 레이저 코루틴(래퍼) 실행
            proj.onHitGround = (impactPos) =>
            {
                _pendingLasers++; // 시작 전 증가
                StartCoroutine(CoLaserWrapper(impactPos));
            };
        }

        float t = 0f;
        while (t < time && web != null)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / time);
            u = arcCurve.Evaluate(u);

            Vector3 pos = Vector3.Lerp(start, end, u);
            float parabola = -4f * height * (u - 0.5f) * (u - 0.5f) + height;
            pos.y += parabola;

            web.transform.position = pos;
            yield return null;
        }

        // 포물선 종료 → 낙하 모드
        if (proj != null) proj.FinishArc();
    }

    // == 레이저 래퍼: 끝나면 카운터 감소 + 종료 판단 ==
    IEnumerator CoLaserWrapper(Vector3 impactPos)
    {
        yield return StartCoroutine(CoLaserFromImpact(impactPos));
        _pendingLasers = Mathf.Max(0, _pendingLasers - 1);
        TrySelfOff();
    }

    void TrySelfOff()
    {
        if (selfOffOnEnd && !_isFiring && _pendingLasers <= 0)
            gameObject.SetActive(false);
    }

    // == 레이저 ==
    IEnumerator CoLaserFromImpact(Vector3 impactPos)
    {
        // 경고 연출
        if (showWarnOnImpact && gWarnArea)
        {
            gWarnArea.transform.position = impactPos;
            gWarnArea.SetActive(true);

            if (warnScaleUp)
            {
                gWarnArea.transform.localScale = Vector3.zero;
                LeanTween.scale(gWarnArea, warnTargetScale, Mathf.Max(0f, warnScaleTime));
            }
            yield return StartCoroutine(CoWarnFade(0f, 1f, Mathf.Max(0f, warnFadeIn)));
            if (warnHold > 0f) yield return new WaitForSeconds(warnHold);
            yield return StartCoroutine(CoWarnFade(1f, 0f, Mathf.Max(0f, warnFadeOut)));

            gWarnArea.SetActive(false);
            if (warnScaleUp) gWarnArea.transform.localScale = warnInitialScale;
        }

        if (postImpactDelay > 0f) yield return new WaitForSeconds(postImpactDelay);

        // 레이저 생성
        Vector3 spawnPos = impactPos + laserSpawnOffset;
        spawnPos.z = forceZ;

        GameObject laserGfx = null;
        GameObject laserHit = null;

        if (laserGraphicPrefab)
        {
            laserGfx = Instantiate(laserGraphicPrefab, spawnPos, Quaternion.identity);
            laserGfx.SetActive(true);
            MakeRenderersVisible(laserGfx, laserSortingLayer, laserSortingOrder);

            // 아래→위로 굵어지게
            var t = laserGfx.transform;
            Vector3 s = t.localScale;
            float targetY = (Mathf.Approximately(s.y, 0f) ? 1f : s.y);
            t.localScale = new Vector3(s.x, laserInitialScaleY, s.z);
            if (laserGrowTime > 0f) LeanTween.scaleY(laserGfx, targetY, laserGrowTime).setEaseOutCubic();
            else t.localScale = new Vector3(s.x, targetY, s.z);
        }

        if (laserHitboxPrefab)
        {
            laserHit = Instantiate(laserHitboxPrefab, spawnPos, Quaternion.identity);
            laserHit.SetActive(true);
        }

        // 페이드/플리커 VFX
        yield return StartCoroutine(PlayLaserVFX(laserGfx, laserHit, laserHoldTime));

        // 정리
        if (laserHit) Destroy(laserHit);
        if (laserGfx) Destroy(laserGfx);
    }

    // == 레이저 VFX (FadeIn → Flicker → FadeOut) ==
    IEnumerator PlayLaserVFX(GameObject laserGfx, GameObject laserHit, float hold)
    {
        if (laserGfx == null)
        {
            if (hold > 0f) yield return new WaitForSeconds(hold);
            yield break;
        }

        var srs = laserGfx.GetComponentsInChildren<SpriteRenderer>(true);
        var mrs = laserGfx.GetComponentsInChildren<MeshRenderer>(true);
        var cgs = laserGfx.GetComponentsInChildren<CanvasGroup>(true);

        var srBase = new Dictionary<SpriteRenderer, Color>(srs.Length);
        foreach (var sr in srs) if (sr) srBase[sr] = sr.color;

        var mrBase = new Dictionary<Material, Color>();
        foreach (var mr in mrs)
        {
            if (!mr || mr.sharedMaterial == null) continue;
            var mat = mr.material; // 인스턴스
            Color baseCol = mat.HasProperty("_Color") ? mat.color : Color.white;
            mrBase[mat] = baseCol;
        }

        float t;

        // Fade-In
        if (laserFadeIn && laserFadeInTime > 0f)
        {
            t = 0f;
            while (t < laserFadeInTime)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / laserFadeInTime);

                foreach (var kv in srBase) { var c = kv.Value; c.a = kv.Value.a * k; kv.Key.color = c; }
                foreach (var kv in mrBase)
                {
                    var mat = kv.Key; var c = kv.Value; c.a = kv.Value.a * k;
                    if (mat.HasProperty("_Color")) mat.color = c;
                    if (laserUseEmission && mat.HasProperty("_EmissionColor"))
                    {
                        mat.EnableKeyword("_EMISSION");
                        mat.SetColor("_EmissionColor", c * Mathf.LinearToGammaSpace(1f));
                    }
                }
                foreach (var cg in cgs) if (cg) cg.alpha = k;
                yield return null;
            }
        }
        else
        {
            foreach (var kv in srBase) { var c = kv.Value; c.a = kv.Value.a; kv.Key.color = c; }
            foreach (var kv in mrBase)
            {
                var mat = kv.Key; var c = kv.Value;
                if (mat.HasProperty("_Color")) mat.color = c;
                if (laserUseEmission && mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", c * Mathf.LinearToGammaSpace(1f));
                }
            }
            foreach (var cg in cgs) if (cg) cg.alpha = 1f;
        }

        // Flicker
        float elapsed = 0f;
        while (elapsed < hold)
        {
            elapsed += Time.deltaTime;
            float noise = laserFlicker ? (Mathf.PerlinNoise(Time.time * laserFlickerFreq, 0f) * 2f - 1f) : 0f;
            float amp = Mathf.Max(0f, 1f + noise * laserFlickerIntensity);

            foreach (var kv in srBase) { var c = kv.Value; c.a = Mathf.Clamp01(kv.Value.a * amp); kv.Key.color = c; }
            foreach (var kv in mrBase)
            {
                var mat = kv.Key; var baseCol = kv.Value;
                var c = baseCol; c.a = Mathf.Clamp01(baseCol.a * amp);
                if (mat.HasProperty("_Color")) mat.color = c;
                if (laserUseEmission && mat.HasProperty("_EmissionColor"))
                    mat.SetColor("_EmissionColor", c * Mathf.LinearToGammaSpace(amp));
            }
            foreach (var cg in cgs) if (cg) cg.alpha = Mathf.Clamp01(amp);
            yield return null;
        }

        // Fade-Out
        if (laserFadeOut && laserFadeOutTime > 0f)
        {
            t = 0f;
            while (t < laserFadeOutTime)
            {
                t += Time.deltaTime;
                float k = 1f - Mathf.Clamp01(t / laserFadeOutTime);

                foreach (var kv in srBase) { var c = kv.Value; c.a = kv.Value.a * k; kv.Key.color = c; }
                foreach (var kv in mrBase)
                {
                    var mat = kv.Key; var baseCol = kv.Value;
                    var c = baseCol; c.a = baseCol.a * k;
                    if (mat.HasProperty("_Color")) mat.color = c;
                    if (laserUseEmission && mat.HasProperty("_EmissionColor"))
                        mat.SetColor("_EmissionColor", c * Mathf.LinearToGammaSpace(k));
                }
                foreach (var cg in cgs) if (cg) cg.alpha = k;
                yield return null;
            }
        }
    }

    // == WarnArea 유틸 ==
    IEnumerator CoWarnFade(float from, float to, float time)
    {
        if (time <= 0f) { SetWarnAlpha(to); yield break; }

        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / time);
            SetWarnAlpha(a);
            yield return null;
        }
        SetWarnAlpha(to);
    }

    void CacheWarnArea()
    {
        if (!gWarnArea) return;
        warnSprites.Clear();
        warnCanvas = null;
        warnInitialScale = gWarnArea.transform.localScale;
        warnCanvas = gWarnArea.GetComponentInChildren<CanvasGroup>(true);
        if (warnCanvas == null) gWarnArea.GetComponentsInChildren(true, warnSprites);
        SetWarnAlpha(0f);
        gWarnArea.SetActive(false);
    }

    void SetWarnAlpha(float a)
    {
        if (!gWarnArea) return;

        if (warnCanvas != null) warnCanvas.alpha = a;
        else
        {
            for (int i = 0; i < warnSprites.Count; i++)
            {
                var sr = warnSprites[i];
                if (!sr) continue;
                var c = sr.color; c.a = a; sr.color = c;
            }
        }
    }

    // == 렌더러 가시화 ==
    void MakeRenderersVisible(GameObject go, string sortingLayer, int sortingOrder)
    {
        if (go == null) return;

        var srs = go.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var sr in srs)
        {
            if (!sr) continue;
            sr.enabled = true;
            var c = sr.color; c.a = 1f; sr.color = c;
            if (!string.IsNullOrEmpty(sortingLayer)) sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = sortingOrder;
        }

        var mrs = go.GetComponentsInChildren<MeshRenderer>(true);
        foreach (var mr in mrs)
        {
            if (!mr) continue;
            mr.enabled = true;
            if (mr.sharedMaterial && mr.sharedMaterial.HasProperty("_Color"))
            {
                var col = mr.material.color; col.a = 1f; mr.material.color = col;
            }
        }

        var cgs = go.GetComponentsInChildren<CanvasGroup>(true);
        foreach (var cg in cgs) if (cg) cg.alpha = 1f;
    }

    // == 색상 유틸 ==
    void CacheColorTargetAndBase()
    {
        if (colorTarget == null)
        {
            colorTarget = GetComponent<Renderer>();
            if (colorTarget == null) colorTarget = GetComponentInChildren<Renderer>();
        }
        if (colorTarget != null)
        {
            runtimeMat = colorTarget.material;
            baseColor = runtimeMat.HasProperty("_Color") ? runtimeMat.color : Color.white;
        }
        else baseColor = Color.white;
    }

    void SetColor(Color c)
    {
        if (colorTarget != null && runtimeMat != null && runtimeMat.HasProperty("_Color"))
            runtimeMat.color = c;
        else gameObject.LeanColor(c, 0f);
    }

    void TryRestoreBaseColor()
    {
        if (colorTarget != null && runtimeMat != null && runtimeMat.HasProperty("_Color"))
            runtimeMat.color = baseColor;
        else gameObject.LeanColor(baseColor, 0f);
    }

    // == 2D 회전(Z축 기준) ==
    Vector3 Rotate2D(Vector3 v, float deg)
    {
        float r = deg * Mathf.Deg2Rad;
        float cs = Mathf.Cos(r);
        float sn = Mathf.Sin(r);
        return new Vector3(v.x * cs - v.y * sn, v.x * sn + v.y * cs, v.z);
    }
}
