using UnityEngine;

public class Escalator : MonoBehaviour
{
    InArea inArea;
    Transform player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inArea = GetComponent<InArea>();
        player = GameObject.FindWithTag("Player").transform;
        transform.position = new Vector3(transform.position.x, upY, 0);
    }

    bool escInput = true;
    int direction = -1;
    public float upY;
    public float downY;
    float time =2;
    // Update is called once per frame
    void Update()
    {
        if (inArea.inArea && escInput)
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                escInput = false;
                if (direction == -1)
                {
                    transform.LeanMoveY(downY, time)
                    .setOnUpdate((float t)=>
                    {
                        player.position = transform.position + Vector3.up;
                    })
                    .setOnComplete(() =>
                    {
                        direction = 1;
                        escInput = true;
                    });
                }
                else
                {
                    transform.LeanMoveY(upY, time)
                    .setOnUpdate((float t)=>
                    {
                        player.position = transform.position + Vector3.up;
                    })
                    .setOnComplete(() =>
                    {
                        direction = -1;
                        escInput = true;
                    });
                }
            }
        }
    }
}
