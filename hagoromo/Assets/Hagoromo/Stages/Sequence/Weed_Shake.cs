using UnityEngine;
using System.Collections;

public class Weed_Shake : MonoBehaviour
{
    float origin_x = 0;
    void Start() {
        origin_x = transform.position.x;
    }
    public void Shake()
    {
        transform.LeanMoveX(origin_x + shake_dist, 0.05f).setLoopCount(shake_cnt);
    }
    int shake_cnt = 5;
    float shake_dist = 0.2f;
}
