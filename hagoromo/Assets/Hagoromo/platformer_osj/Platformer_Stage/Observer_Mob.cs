using UnityEngine;

public class Observer_Mob : MonoBehaviour
{
    Transform tPlayer;
    Player_Danbo player_Danbo;
    void Start() {
        tPlayer = GameObject.FindWithTag("Player").transform;
        player_Danbo = tPlayer.GetComponent<Player_Danbo>();
    }
    int my_dir = 1;
    void Update()
    {
        float dir = tPlayer.position.x - transform.position.x;

        if (my_dir * dir >= 0&&!player_Danbo.inDanbo)
        {
            //detected
        }
    }
}
