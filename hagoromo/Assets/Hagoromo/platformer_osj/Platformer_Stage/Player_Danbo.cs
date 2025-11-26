using UnityEngine;

public class Player_Danbo : MonoBehaviour
{
    public bool inDanbo = false;
    Player_Move player_Move;

    void Start()
    {
        player_Move = GetComponent<Player_Move>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            inDanbo = !inDanbo;
            player_Move.enabled = !inDanbo;
        }
    }
}
