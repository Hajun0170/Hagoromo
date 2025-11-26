using UnityEngine;

public class FaceExample : MonoBehaviour
{
    public void Face() => Dialogue.Instance.ShowDialogueWithFace(transform.position, "Hi.", "Laonnu");
}
