using UnityEngine;
using System;

public class WebProjectile : MonoBehaviour
{
    public Action<Vector3> onHitGround;
    public float fallSpeed = 5f;      // 포물선 끝난 후 낙하 속도
    public float lifeTime = 10f;

    private bool landed = false;
    private bool arcFinished = false;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // 포물선 끝났는데 아직 땅에 안 닿았다면 낙하
        if (arcFinished && !landed)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        }
    }

    public void FinishArc()
    {
        // Crawler_Beam에서 포물선 코루틴 끝날 때 호출
        arcFinished = true;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (landed) return;

        if (col.CompareTag("Ground"))
        {
            landed = true;
            onHitGround?.Invoke(transform.position);
            Destroy(gameObject, 0.05f);
        }
        else if (col.CompareTag("Player"))
        {
            Destroy(gameObject, 0.05f);
        }
    }
}
