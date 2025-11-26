using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Camera : MonoBehaviour
{
    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }
    void Update()
    {
        var destination = player.position+Vector3.up-new Vector3(0,0,10);
        var dist = Vector2.Distance(destination, transform.position);
        if (dist > 2f)
            transform.position = Vector3.MoveTowards(transform.position, destination, Time.deltaTime*dist*2);   
    }
}
