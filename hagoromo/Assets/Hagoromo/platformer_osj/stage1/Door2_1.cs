using UnityEngine;

public class Door2_1 : MonoBehaviour
{
    public Transform target;
    Transform player;
    void Start() {
        player = GameObject.FindWithTag("Player").transform;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) && Vector2.Distance(player.position, transform.position) < 1.5f)
        {
            player.position = target.position;
        }
    }
}
