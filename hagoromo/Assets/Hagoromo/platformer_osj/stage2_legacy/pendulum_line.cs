using UnityEngine;

public class pendulum_line : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lr = GetComponent<LineRenderer>();
    }
    LineRenderer lr;
    public Transform p1, p2;
    // Update is called once per frame
    void Update()
    {
        lr.SetPosition(0, p1.position);
        lr.SetPosition(1, p2.position);
    }
}
