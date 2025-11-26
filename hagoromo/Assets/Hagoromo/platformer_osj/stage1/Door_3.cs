using UnityEngine;

public class Door_3 : MonoBehaviour
{
    public Ssen_Mob ssen_mob;
    Transform player;
    void Start() {
        player = GameObject.FindWithTag("Player").transform;
    }
    void Update()
    {
        if (Vector2.Distance(player.position, transform.position) < 1.5f)
        {
            gameObject.SetActive(false);
            ssen_mob.Init();
        }
    }
}