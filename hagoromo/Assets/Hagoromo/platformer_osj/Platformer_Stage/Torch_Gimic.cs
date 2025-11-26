using UnityEngine;

public class Torch_Gimic : MonoBehaviour
{
    SpriteRenderer sr;
    Torch_Manager torch_Manager;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        torch_Manager = FindFirstObjectByType<Torch_Manager>();
    }
    public int index = 0;
    bool trigger = true;

    void OnMouseDown()
    {
        trigger = !trigger;
        sr.color = (trigger) ? Color.white : Color.black;
        torch_Manager.Torch_Update(index, trigger);
    }
}
