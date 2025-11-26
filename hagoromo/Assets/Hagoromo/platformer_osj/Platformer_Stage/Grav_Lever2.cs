using UnityEngine;

public class Grav_Lever2 : MonoBehaviour
{
    InArea inArea;
    Transform player;

    GravPuzzle_Manager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<GravPuzzle_Manager>();
        player = GameObject.FindWithTag("Player").transform;
        inArea = GetComponent<InArea>();
    }

    // Update is called once per frame
    void Update()
    {
        bool playerIsUp = (player.position.y > transform.position.y);
        manager.onPlayer = inArea.inArea && playerIsUp;
    }
}
