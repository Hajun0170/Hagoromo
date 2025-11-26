using UnityEngine;

public class Player_Revive : MonoBehaviour
{
    Player_Move player_Move;
    Player_Command player_Command;
    Player_Animation player_Animation;
    void Start()
    {
        player_Move = GetComponent<Player_Move>();
        player_Command = GetComponent<Player_Command>();
        player_Animation = GetComponent<Player_Animation>();
    }
    public void Revive()
    {
        MyData.Instance.hp = 10;
        player_Move.enabled = true;
        player_Command.enabled = true;
        player_Animation.UpdateState(7);
    }
}
