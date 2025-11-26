using UnityEngine;

public class GravPuzzle_Manager : MonoBehaviour
{
    float moveTime = 1;

    public Transform tPiston, lever1, lever2;

    public bool onPlayer = false;//위에 플레이어가 올라갔는지

    float time = 1f;// time/2 -> 한번 피스톤

    //가는 거리:: -3~ 0.18
    void Start()
    {
        tPlayer = GameObject.FindWithTag("Player").transform;
        lr.positionCount = 4;
        float mid = (-3 + 0.18f) / 2;
        lever1.position = new Vector2(lever1.position.x, mid);
        lever2.position = new Vector2(lever2.position.x, mid);
        tPiston.LeanMoveX(-32, 1).setLoopPingPong()
        .setOnUpdate((float t)=>
        {
            if (t > 0.8f)
            {
                float gap = Mathf.Abs(t - chargeTime);
                if (gap <= 0.1f)
                {
                    //게임 끝
                    enabled = false;
                    lever1.GetChild(0).transform.position = tPiston.transform.position + Vector3.right * 2;
                    lever1.GetChild(0).LeanMove(new Vector2(-18.14f, 1.2f), 0.7f);
                    k_act.Activate();
                    LeanTween.cancel(tPiston.gameObject);
                    //린트윈 멈추기
                    gStatue.SetActive(!Map2Save.Instance.god4);
                    Map2Save.Instance.god4 = true;
                }
            }
        });
    }
    [SerializeField] GameObject gStatue;
    [SerializeField] Karasu_Activate k_act;
    float chargeTime = 0;
    [SerializeField] LineRenderer lr;
    Transform tPlayer;
    void Update()
    {
        if (onPlayer)
        {
            chargeTime += Time.deltaTime;
            if (chargeTime > 0.9f)
            {
                tPlayer.Translate(Vector2.right * 1.5f);
            }
        }
        else
        {
            chargeTime -= Time.deltaTime;
        }
        chargeTime = Mathf.Clamp(chargeTime, 0, 1.0f);

        float mid_l = 1.59f;
        float lever1_y = -3 + (mid_l) * chargeTime * 2;
        float lever2_y = 0.18f - (mid_l) * chargeTime * 2;

        lever1.position = new Vector2(lever1.position.x, lever1_y);
        lever2.position = new Vector2(lever2.position.x, lever2_y);

        Vector3[] points = new Vector3[4]{
            lever1.position,
            new Vector3(lever1.position.x,2.5f),
            new Vector3(lever2.position.x,2.5f),
            lever2.position
        };
        lr.SetPositions(points);
    }
}
