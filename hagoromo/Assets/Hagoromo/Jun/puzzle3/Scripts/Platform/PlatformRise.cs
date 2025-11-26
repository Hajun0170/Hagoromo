using UnityEngine;
using System.Collections;

public class PlatformRise : MonoBehaviour
{
    public Vector3 vTargetLocalPosition;
    private Vector3 vStartLocalPosition;
    private Collider2D cCollider;
    private bool bIsRisen = false;
    public float fRiseSpeed = 2f;

    private Coroutine crRiseRoutine;

    void Awake()
    {
        vStartLocalPosition = transform.localPosition;
        cCollider = GetComponent<Collider2D>();
        if (cCollider != null)
            cCollider.enabled = false;
    }

    public void Rise()
    {
        if (bIsRisen) return;

        if (crRiseRoutine != null)
            StopCoroutine(crRiseRoutine);

        crRiseRoutine = StartCoroutine(RiseCoroutine());
    }

    IEnumerator RiseCoroutine()
    {
        bIsRisen = true;

        if (cCollider != null)
            cCollider.enabled = true;

        while (Vector3.Distance(transform.localPosition, vTargetLocalPosition) > 0.01f)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition, vTargetLocalPosition, fRiseSpeed * Time.deltaTime);
            yield return null;
        }

        transform.localPosition = vTargetLocalPosition;
        crRiseRoutine = null;
    }

    public void ResetPlatform()
    {
        if (crRiseRoutine != null)
            StopCoroutine(crRiseRoutine);

        transform.localPosition = vStartLocalPosition;
        bIsRisen = false;

        if (cCollider != null)
            cCollider.enabled = false;
    }

#if UNITY_EDITOR
    [ContextMenu("Set Current Position as Target")]
    void SetTargetToCurrent()
    {
        vTargetLocalPosition = transform.localPosition;
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
