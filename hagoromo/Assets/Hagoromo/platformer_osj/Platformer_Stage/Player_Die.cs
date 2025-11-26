using UnityEngine;

public class Player_Die : MonoBehaviour
{
    bool die = false;
    Player_Move player_Move;
    Player_Command player_Command;
    Player_Animation player_Animation;
    void Start()
    {
        player_Move = GetComponent<Player_Move>();
        player_Command = GetComponent<Player_Command>();
        player_Animation = GetComponent<Player_Animation>();
    }
    void Update()
    {
        if (!die && MyData.Instance.hp <= 0)
        {
            die = true;
            player_Move.enabled = false;
            player_Command.enabled = false;
            player_Animation.UpdateState(6);
        }
    }
}
