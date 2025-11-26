using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Utah : MonoBehaviour
{
    int index = 0;
    double time;
    Stage stage;
    private void Start()
    {
        stage = FindObjectOfType<Stage>();
    }
    void Update()
    {
        if (index == 0 && Input.GetKeyDown(KeyCode.W))
        {
            index = 1;
            time = Time.time;
        }

        if (index == 1)
        {
            if (Time.time - time > 1f) index = 0;
            else if (Time.time - time > 0.5f)
            {
                print("Ima!");
                if (Input.GetKey(KeyCode.S))
                {
                    GetComponent<SpriteRenderer>().color = Color.black;
                    print("Good!");
                    stage.OpenDoor1();
                }
            }
        }
    }
}
