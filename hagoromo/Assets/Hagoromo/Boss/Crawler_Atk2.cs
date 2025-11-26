using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Crawler_Atk2 : MonoBehaviour
{
    //아래에서 손나옴
    public Transform t;
    public RtmPattern pattern;

    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        StartAttack();
    }
    public void StartAttack() => StartCoroutine(Coroutine());

    public void Sucd()
    {
        t.gameObject.SetActive(false);
    }

    public void Fail()
    {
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
