using System;
using UnityEngine;

public class Boss1Trigger : MonoBehaviour
{
    public Transform door1;
    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(player.position, transform.position) < 1.5f && Input.GetKeyDown(KeyCode.W))
        {
            door1.LeanMoveY(1, 1).setOnComplete(() =>
            {
                this.enabled = false;
            });
       } 
    }
}
