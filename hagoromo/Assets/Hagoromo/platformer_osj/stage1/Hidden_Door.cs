using UnityEngine;

public class Hidden_Door : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) {
            var collision = Physics2D.OverlapBoxAll(transform.position, transform.localScale, 0);
            foreach (var item in collision)
            {
                if (item.transform.CompareTag("Player"))
                {
                    print("openDoor");
                    gameObject.SetActive(false);
                    break;
                }
            }
        }
    }
}
