using System.Collections;
using UnityEngine;

public class Mob1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Stage stage;
    void Start()
    {
        stage = FindFirstObjectByType<Stage>();
    }
    int i = -1;
    // Update is called once per frame
    public void GetEnemy() => i = -2;
    float time;
    [SerializeField] GameObject n1, n2;
    [SerializeField] Sprite s1, s2;//꽉찬이미지
    void Update()
    {
        if (i == -2)
        {
            time = Time.time;
            n1.SetActive(true);
            i = 0;
        }
        if (i == 0)
        {

            if (Time.time - time > 1f)
            {
                //GameOver
                print("GameOver");
                i = -1;
            }
            else
            {
                if (Input.GetKey(KeyCode.W))
                {
                    print("1 good");
                    time = Time.time;
                    i = 1;
                    //Up Clear
                    n2.SetActive(true);
                }
            }
        }
        if (i == 1)
        {
            if (Time.time - time >= 1f)
            {
                n2.GetComponent<SpriteRenderer>().sprite = s2;
                time = Time.time;
                i = 2;
            }
        }
        if (i == 2) {
            if (Time.time - time > 1f)
            {
                print("GameOver");
                i = -1;
            }
            else if (Input.GetKey(KeyCode.S))
            {
                print("GameClear");
                stage.OpenDoor2();
                i = -3;
            }
        }
    }
}
