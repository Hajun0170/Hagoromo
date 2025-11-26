using UnityEngine;

public class Mob : MonoBehaviour
{
    public int HP, SCRD;
    public bool atkable = false;

    public virtual void Attacked(int dmg)
    {
        HP -= dmg;
        thpNscrd.text = $"HP:{HP}<br>S:{SCRD}";
    }

    public virtual void Attacked(int dmg, string msg)
    {
        HP -= dmg;
        thpNscrd.text = $"HP:{HP}<br>S:{SCRD}";
    }

    public TMPro.TMP_Text thpNscrd;
    public virtual void Engage()
    {
        thpNscrd.gameObject.SetActive(true);
        thpNscrd.text = $"HP:{HP}<br>S:{SCRD}";
    }
}
