using UnityEngine;

public class Parkour_Manager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject gGod2;
    void Start()
    {
        gGod2.SetActive(!Map2Save.Instance.god2);
    }

    public void GetStatue()
    {
        Map2Save.Instance.god1 = true;
    }
}
