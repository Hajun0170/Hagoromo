using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//이때 보스 그로기도 진행
public class Copy_Crawler_Atk2 : MonoBehaviour
{
    //아래에서 손나옴
    public Transform t;
    public RtmPattern pattern;

    // ★ 추가: 보스 참조
    public BossUnified boss;

    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        StartAttack();

        // RtmPattern의 UnityEvent 연결을 코드로도 보강(에디터에 이미 연결돼있으면 생략 가능)
        if (pattern)
        {
            pattern.sucd_events.AddListener(Sucd);
            pattern.fail_events.AddListener(Fail);
        }

    }
    public void StartAttack() => StartCoroutine(Coroutine());

    public void Sucd()
    {
        // 커맨드 성공 → 한 칸 감소
        if (boss) boss.OnCommandSequenceSuccess(1);
        t.gameObject.SetActive(false);
    }

    public void Fail()
    {
        if (boss) boss.OnCommandSequenceFail();
        print("FAIL");
        StartCoroutine(Player_Fix());
    }
    IEnumerator Player_Fix()
    {
        yield return null;
        print(player == null);
        var p_move = player.GetComponent<Player_Move>();
        var p_com = player.GetComponent<Player_Command>();
        var rb = player.GetComponent<Rigidbody2D>();

        p_com.enabled = false;
        p_move.enabled = false;
        rb.bodyType = RigidbodyType2D.Kinematic;

        yield return new WaitForSeconds(2);

        p_com.enabled = true;
        p_move.enabled = true;
        rb.bodyType = RigidbodyType2D.Dynamic;

        t.gameObject.SetActive(false);
    }
    IEnumerator Coroutine()
    {
        yield return null;
        t.gameObject.SetActive(true);
        t.localScale = new Vector3(1, 1, 1);
        t.LeanScale(new Vector3(30, 30, 5), 1);
        yield return new WaitForSeconds(0.5f);  
        pattern.GetEnemy();

    }

}
