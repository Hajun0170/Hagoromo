/*using UnityEngine

public class ArmHitbox : MonoBehaviour
{
    public int damage = 10;
    public float activeTime = 0.5f;

    void OnTriggerEnter(Collider other) // 2D라면 OnTriggerEnter2D
    {
        if (other.CompareTag("Player"))
        {
            var hp = other.GetComponent<Mo>();
            if (hp) hp.TakeDamage(damage);
        }
    }
}
*/