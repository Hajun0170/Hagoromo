using UnityEngine;

public class UnvisibleBridge : MonoBehaviour
{
    public Transform b1, b2, b3;
    [ContextMenu("GetBridge")]
    public void GetBridgeVisible()
    {
        b1.LeanMoveY(-2.5f, 1);
        b2.LeanMoveY(-2.5f, 1).setDelay(1);
        b3.LeanMoveY(-2.5f, 1).setDelay(2);
    }
}
