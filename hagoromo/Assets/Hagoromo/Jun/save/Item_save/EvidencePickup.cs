using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EvidencePickup : MonoBehaviour
{
    public Map3_Stage_Manager manager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && manager)
            manager.TryCollectEvidence();
    }
}
