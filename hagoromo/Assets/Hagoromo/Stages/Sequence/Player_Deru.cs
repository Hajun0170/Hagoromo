using UnityEngine;

public class Player_Deru : MonoBehaviour
{
    public Transform player, pig;


    float appear_time = 3;
    public void Appear()
    {
        player.position = new Vector3(-10.5f, player.position.y, player.position.z);
        player.GetComponent<Player_Animation>().UpdateState(1, 0);
        pig.position = new Vector3(-11.5f, pig.position.y, pig.position.z);

        player.LeanMoveX(0, appear_time)
        .setOnComplete(() =>
        player.GetComponent<Player_Animation>().UpdateState(0, 0));

        pig.LeanMoveX(-1, appear_time);
    }
    float disappear_time = 4;
    public void DisAppear()
    {
        player.GetComponent<Player_Animation>().UpdateState(-1, 0);

        player.LeanMoveX(-23, disappear_time)
        .setOnComplete(() =>
        {
            player.GetComponent<Player_Animation>().UpdateState(0, 0);
            Camera.main.transform.LeanMoveX(-25f, 2);
        });
    }
}
