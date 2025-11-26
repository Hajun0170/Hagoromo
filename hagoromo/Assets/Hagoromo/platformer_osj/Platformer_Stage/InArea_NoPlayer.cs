using UnityEngine;
using UnityEngine.Events;

public class InArea_NoPlayer : MonoBehaviour
{
    public bool inArea = false;
    Collider2D col2D;
    public UnityEvent inArea_event;
    void Start()
    {
        col2D = GetComponent<Collider2D>();
    }
    void Update()
    {
        RaycastHit2D[] list = new RaycastHit2D[50];
        col2D.Cast(Vector2.zero, list);
        bool flag = false;
        if (list != null)
        {
            foreach (var item in list)
            {
                if (item.transform == null) continue;
                if (!item.transform.CompareTag("Player"))
                {
                    flag = true;
                }
            }
        }
        if (flag != inArea)
        {

            inArea = flag;
            if (inArea&&inArea_event!=null) inArea_event.Invoke();
        }
    }
}
