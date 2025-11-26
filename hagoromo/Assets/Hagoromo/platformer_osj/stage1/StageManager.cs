using UnityEngine;

public class StageManager : MonoBehaviour
{
    private static StageManager instance;
    public static StageManager Instance
    {
        get
        {
            if (instance == null) instance = FindFirstObjectByType<StageManager>();
            return instance;
        }
    }

    [SerializeField] UnvisibleBridge unvisibleBridge;
    public void OpenBridge()
    {
        unvisibleBridge.GetBridgeVisible();
    }
}