using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Torch : MonoBehaviour
{
    /*
    닿은상태에서 앉으면 켜지거나 꺼짐
    효과음 있음
    */
    SpriteRenderer sr;
    Transform player;
    Stage stage;
    public int i;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        player = GameObject.FindWithTag("Player").transform;
        stage = FindObjectOfType<Stage>();
    }
    public int A = 0;
    bool inBound = false;
    void Update()
    {
        inBound = (Vector2.Distance(transform.position, player.position) < 1);
        if (inBound && Input.GetKeyDown(KeyCode.S))
        {
            A = (A == 0) ? 1 : 0;
            sr.color = (A == 0) ? Color.black : Color.white;
            stage.SetTorch(i, A);
        }
    }
}
