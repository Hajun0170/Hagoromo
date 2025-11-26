using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laonnu_Following : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        tPlayer = GameObject.FindWithTag("Player").transform;
        sr = GetComponent<SpriteRenderer>();
    }
    Transform tPlayer;
    SpriteRenderer sr;
    // Update is called once per frame
    void Update()
    {
        var dist = (tPlayer.position - transform.position).sqrMagnitude;
        if (dist > 1)
            transform.position = Vector3.MoveTowards(transform.position, tPlayer.position, Time.deltaTime * dist);

        bool isRight = (tPlayer.position.x > transform.position.x);
        sr.flipX = isRight;
    }
}
