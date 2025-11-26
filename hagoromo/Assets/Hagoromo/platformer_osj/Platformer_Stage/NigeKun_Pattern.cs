using UnityEngine;

public class NigeKun_Pattern : Mob
{
    Transform player;
    NigeKun_Animation anim;
    void Start()
    {
        gFeath.SetActive(!Map2Save.Instance.feather4);
        anim = GetComponent<NigeKun_Animation>();
        player = GameObject.FindWithTag("Player").transform;
    }
    float yCond = 0.5f;
    float xCond = 6;

    bool isUpFloor = false;

    float teleport_a = -33;
    float teleport_b = -13;
    float speed = 7;
    [SerializeField] GameObject wall_portal;
    void Update()
    {
        float x_gap = Mathf.Abs(transform.position.x - player.position.x);
        float y_gap = Mathf.Abs(transform.position.y - player.position.y);
        bool playerInBound = (y_gap <= yCond && x_gap <= xCond);

        atkable =  (y_gap<=4&&x_gap <= xCond);

        bool goLeft = (transform.position.x < player.position.x);
        if (playerInBound)
        {
            if (goLeft)
            {
                transform.Translate(Vector2.left * Time.deltaTime * speed);
                if (transform.position.x <= teleport_a)
                {
                    if (isUpFloor)
                    {
                        transform.position = new Vector3(teleport_b, -18.85f);
                        isUpFloor = false;
                    }
                    else
                    {
                        transform.position = new Vector3(teleport_b, -14f);
                        isUpFloor = true;
                    }
                }
                anim.UpdateState(2);
            }
            else
            {
                transform.Translate(Vector2.right * Time.deltaTime * speed);
                if (transform.position.x >= teleport_b)
                {
                    if (isUpFloor)
                    {
                        transform.position = new Vector3(teleport_a, -18.85f);
                        isUpFloor = false;
                    }
                    else
                    {
                        transform.position = new Vector3(teleport_a, -14f);
                        isUpFloor = true;
                    }
                }
                anim.UpdateState(1);
            }
        }
        else
        {
            anim.UpdateState(0);
        }
    }
    [SerializeField] GameObject gFeath;
    public override void Attacked(int dmg, string msg)
    {
        //뺏기로만
        if (msg == "steal")
        {
            gameObject.SetActive(false);
            wall_portal.SetActive(false);

            if (!Map2Save.Instance.feather4) MyData.Instance.feather++;
            Map2Save.Instance.feather4 = true;
        }
    }
}
