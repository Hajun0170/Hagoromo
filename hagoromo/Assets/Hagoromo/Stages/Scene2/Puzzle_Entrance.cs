using UnityEngine;

public class Puzzle_Entrance : MonoBehaviour
{
    public GameObject Feather;
    void Start()
    {
        Feather.SetActive(!Map2Save.Instance.feather1);
    }
    public void GetFeather()
    {
        Map2Save.Instance.feather1 = true;
    }
}
