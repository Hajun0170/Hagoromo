using Unity.VisualScripting;
using UnityEngine;

public class RotateBridge : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }
    public int i = -1;
    public Transform tBridge;
    public GameObject gDoor;
    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, player.position) > 1.5f) return;
        
        if (Input.GetKeyDown(KeyCode.S))
        {
            switch (i)
            {
                case -1:
                    gDoor.SetActive(false);
                    tBridge.LeanRotate(Vector3.zero, 1);
                    i = 0;
                    break;
                case 0:
                    gDoor.SetActive(true);
                    i = 1;
                    break;
                case 1:
                    gDoor.SetActive(false);
                    tBridge.rotation = Quaternion.Euler(0, 0, -90);
                    i = -1;
                    break;
                default: break;
            }
        }
    }
}
