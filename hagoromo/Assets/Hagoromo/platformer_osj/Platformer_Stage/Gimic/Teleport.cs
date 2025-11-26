using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Vector2 target;
    Transform tPlayer;

    void Start() {
        tPlayer = GameObject.FindWithTag("Player").transform;
    }
    public void DoTeleport() => tPlayer.position = target;
}
