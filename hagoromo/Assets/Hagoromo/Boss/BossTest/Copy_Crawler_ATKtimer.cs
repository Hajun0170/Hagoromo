using UnityEngine;

public class Copy_Crawler_ATKtimer : MonoBehaviour
{
    Transform bar;
    void OnEnable()
    {
        if(bar==null)bar=transform.GetChild(0);
        bar.localPosition = new Vector2(0, 0);
        bar.LeanMoveLocalX(-1, 2)
        .setOnComplete(() => gameObject.SetActive(false));
    }
}
