using UnityEngine;

public class pendulum_ride : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }
    Transform player;
    // Update is called once per frame
    bool ride = false;
    public void GetRide() => ride = true;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) ride = false;
        if (ride)
        {
            player.position = transform.position;   
        }
    }
}
