using UnityEngine;

public class KanaAmi : MonoBehaviour
{
    public Sprite close, open;
    Transform tPlayer;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        tPlayer = GameObject.FindWithTag("Player").transform;
    }
    void Update()
    {
        if (tPlayer.position.x > transform.position.x)
        {
            sr.sprite = open;
        }
        else
        {
            sr.sprite = close;
        }
    }
}
