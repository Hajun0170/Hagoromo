using UnityEngine;

public class Copy_Crawler_UpDown : MonoBehaviour
{
    public GameObject gUp, gDown;
    [ContextMenu("GoUp")]
    public void GoUp()
    {
        gDown.LeanMoveY(30, 1)
        .setOnComplete(() =>
        {
            gDown.SetActive(false);
            gUp.SetActive(true);
        });
    }
    [ContextMenu("GoDown")]
    public void GoDown()
    {
        gDown.SetActive(true);
        gDown.LeanMoveY(1.3f, 1)
        .setOnComplete(() =>
        {
            gUp.SetActive(false);
        });
    }
}
