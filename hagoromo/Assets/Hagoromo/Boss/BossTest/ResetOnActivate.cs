using UnityEngine;
using System.Collections.Generic;
#if DOTWEEN_EXISTS
using DG.Tweening;
#endif

public class ResetOnActivate : MonoBehaviour
{
    // 스냅샷
    private Transform tRoot;
    private Vector3 vLocalPos;
    private Quaternion qLocalRot;
    private Vector3 vLocalScale;

    // 자식 활성상태 스냅샷
    private List<Transform> lChildren = new List<Transform>();
    private List<bool> lChildrenActive = new List<bool>();

    // 컴포넌트 스냅샷(선택)
    private Rigidbody2D rb2d;
    private Rigidbody rb3d;
    private Animator[] aAnimators;
    private ParticleSystem[] aParticles;
    private TrailRenderer[] aTrails;
    private Collider2D[] aCol2D;
    private Collider[] aCol3D;

    void Awake()
    {
        tRoot = transform;
        vLocalPos = tRoot.localPosition;
        qLocalRot = tRoot.localRotation;
        vLocalScale = tRoot.localScale;

        // 자식 활성상태 저장
        lChildren.Clear(); lChildrenActive.Clear();
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
        {
            if (t == tRoot) continue;
            lChildren.Add(t);
            lChildrenActive.Add(t.gameObject.activeSelf);
        }

        rb2d = GetComponent<Rigidbody2D>();
        rb3d = GetComponent<Rigidbody>();
        aAnimators = GetComponentsInChildren<Animator>(true);
        aParticles = GetComponentsInChildren<ParticleSystem>(true);
        aTrails = GetComponentsInChildren<TrailRenderer>(true);
        aCol2D = GetComponentsInChildren<Collider2D>(true);
        aCol3D = GetComponentsInChildren<Collider>(true);
    }

    void OnDisable()
    {
        // 트윈/코루틴/파티클 등 정리
        StopAllCoroutines(); // 이 컴포넌트의 코루틴만 정지(다른 스크립트의 코루틴은 SetActive(false)로 이미 멈춤)
#if DOTWEEN_EXISTS
        // 이 객체/자식에 걸린 트윈 강제 종료
        DOTween.Kill(gameObject, complete: true);
#endif
        // 파티클/트레일 정리
        foreach (var ps in aParticles) { if (ps) { ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); } }
        foreach (var tr in aTrails)   { if (tr) { tr.Clear(); } }
    }

    void OnEnable()
    {
        // 트랜스폼 원복
        tRoot.localPosition = vLocalPos;
        tRoot.localRotation = qLocalRot;
        tRoot.localScale    = vLocalScale;

        // 자식 활성상태 원복
        for (int i = 0; i < lChildren.Count; i++)
        {
            if (lChildren[i]) lChildren[i].gameObject.SetActive(lChildrenActive[i]);
        }

        // 물리 원복
        if (rb2d)
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.angularVelocity = 0f;
            rb2d.Sleep(); rb2d.WakeUp();
        }
        if (rb3d)
        {
            rb3d.linearVelocity = Vector3.zero;
            rb3d.angularVelocity = Vector3.zero;
            rb3d.Sleep(); rb3d.WakeUp();
        }

        // 콜라이더 재활성(혹시 런타임에 비활성되었으면)
        foreach (var c in aCol2D) { if (c) c.enabled = true; }
        foreach (var c in aCol3D) { if (c) c.enabled = true; }

        // 애니메이터 강제 리셋 (트리거 잔류/스테이트 꼬임 방지)
        foreach (var a in aAnimators)
        {
            if (!a) continue;
            a.Rebind();
            a.Update(0f);
        }

        // 선택) 패턴 스크립트에 ResetPattern/Init/Start 같은 메서드명이 있다면 호출 시도
        // (있을 수도/없을 수도 있음 — 확실하지 않음)
        BroadcastMessage("ResetPattern", SendMessageOptions.DontRequireReceiver);
        BroadcastMessage("Init",         SendMessageOptions.DontRequireReceiver);
    }
}
