using UnityEngine;

public class Box : MonoBehaviour
{
    public Transform tBoxHead;
    RtmPattern rtmPattern;
    Transform tPlayer;
    void Start()
    {
        rtmPattern = GetComponent<RtmPattern>();
        rtmPattern.tParent = tBoxHead;
        tPlayer = GameObject.FindWithTag("Player").transform;
    }
    bool init = false;
    void Update()
    {
        if (init) return;
        if (Vector2.Distance(tPlayer.position, transform.position) < 1.5f)
        {
            init = true;
            rtmPattern.GetEnemy();
        }
        tBoxHead.position = transform.position + Vector3.up;
    }
    public void OpenBox()
    {
        transform.LeanScale(Vector2.zero, 0.7f).setOnComplete(() => Destroy(gameObject));
        print("box openned");
    }
}
