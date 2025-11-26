using UnityEngine;

public class pendulum : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<RtmPattern>().GetEnemy();
    }
}
