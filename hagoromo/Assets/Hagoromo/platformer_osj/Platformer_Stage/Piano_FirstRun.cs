using UnityEngine;

public class Piano_FirstRun : MonoBehaviour
{
    public Transform tLaonnu;
    public void Piano_Find()
    {
        Dialogue.Instance.ShowDialogueWithFace
        (tLaonnu.position + Vector3.up,
        "Oh!<br>There's a Piano."
        , "laonnu");
        gameObject.SetActive(false);
    }
}
