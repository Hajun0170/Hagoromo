using UnityEngine;

public class NoteEffect : MonoBehaviour
{
    [SerializeField] Sprite inactive, active;
    SpriteRenderer sr;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    public void DoEffect()
    {
        sr.sprite = active;
        Invoke("DoEffect2", 0.3f);
    }
    void DoEffect2()
    {
        sr.sprite = inactive;
    }
}
