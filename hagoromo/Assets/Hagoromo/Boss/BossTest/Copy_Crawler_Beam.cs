using UnityEngine;

public class Copy_Crawler_Beam : MonoBehaviour
{
    void Start()
    {
        StartAttack();
    }
    void StartAttack()
    {
        gameObject.LeanColor(Color.red, 0.1f)
        .setOnComplete(() => gameObject.LeanColor(Color.white, 0.1f).setDelay(1));
        //빔, 즉살기
    }
}
