using Unity.VisualScripting;
using UnityEngine;

public class Switcher : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }
    public int i = -1;
    public Transform tBridge;
    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, player.position) > 1.5f) return;
        
        if (Input.GetKeyDown(KeyCode.S))
        {
            switch (i)
            {
                case -1:
                    tBridge.LeanRotate(Vector3.zero, 1);
                    i = 0;
                    break;
                case 0:
                    tBridge.LeanRotate(new Vector3(0, 0, 90), 1);
                    i = 1;
                    break;
                case 1:
                    tBridge.rotation = Quaternion.Euler(0, 0, -90);
                    i = -1;
                    break;
                default: break;
            }
        }
    }
}
