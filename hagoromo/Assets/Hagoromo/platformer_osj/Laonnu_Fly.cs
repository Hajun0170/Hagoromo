using UnityEngine;

public class Laonnu_Fly : MonoBehaviour
{
    Collider2D col2D;
    Transform player;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        col2D = GetComponent<Collider2D>();
    }
    float length = 15;
    bool onFinding = false;
    bool findTarget = false;
    void Update()
    {
        if (Input.GetMouseButtonUp(1))
        {
            var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var dir = (Vector2)(mousePos - player.position).normalized;
            var p0 = transform.position;
            var p1 = (Vector2)transform.position + dir * length;
            onFinding = true;
            findTarget = false;
            transform.LeanMove(p1, 1)
            .setOnComplete(() =>
            {
                transform.LeanMove(p0, 1)
                .setOnComplete(() =>
                {
                    onFinding = false;
                });
            });
        }

        if (onFinding)
        {
            RaycastHit2D[] list = new RaycastHit2D[50];
            col2D.Cast(Vector2.zero, list);
            bool flag = false;
            if (list != null)
            {
                foreach (var item in list)
                {
                    if (item.transform == null) continue;
                    if (item.transform.TryGetComponent(out LevelSwitch levelSwitch) && !findTarget)
                    {
                        levelSwitch.Invoke();
                        flag = true;
                        break;
                    }
                }
            }
            if (flag != findTarget)
            {
                findTarget = flag;
            }
        }
    }
}
