using Unity.VisualScripting;
using UnityEngine;

public class Warp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }
    public Transform target;
    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, player.position) > 1.5f) return;

        if (Input.GetKeyDown(KeyCode.W))
        {
            player.position = target.position;
            player.GetComponent<Player_Move>().enabled = false;
            player.GetComponent<Player_Animation>().UpdateState(0, 0);
        }
    }
}
