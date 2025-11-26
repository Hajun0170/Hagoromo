using UnityEngine;

public class Dialogue_Jepan : MonoBehaviour
{
    void Start()
    {
        transform.GetChild(0).LeanMoveX(0, 0.5f);
        transform.GetChild(1).LeanMoveX(0, 0.5f);
    }
}
