using UnityEngine;

public class WeakBlock : MonoBehaviour
{
    public int blockStrength; // 블록의 강도
    public float recreateTime; // 블록 재생성 시간
    int life;
    public Shake shakeEffect; // 흔들림 효과 스크립트
    public ParticleSystem breakEffect; // 블록 파괴 이펙트
    public Transform telPos;
    private void OnEnable()
    {
        life = blockStrength; // 블록이 활성화될 때 강도를 초기화
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.transform.position.x > transform.position.x)
            {
                collision.transform.position = new Vector2(telPos.position.x, collision.transform.position.y);
                life = blockStrength;
            }
            Player_Command playerCommand = collision.gameObject.GetComponent<Player_Command>();
            Player_Move playerMove = collision.gameObject.GetComponent<Player_Move>();

            if (playerCommand.isDashing)
            {
                playerCommand.StopDash();
                playerMove.BounceBack(collision.contacts[0].normal, 5f);
                shakeEffect.Shaking();
                breakEffect.Play();
                life--;

                if (life <= 0)
                {
                    BreakBlock();
                }
            }
        }
    }
    void BreakBlock()
    {
        gameObject.SetActive(false);
        Invoke("ReCreateBlock", recreateTime);
    }
    void ReCreateBlock()
    {
        gameObject.SetActive(true);
    }
}
