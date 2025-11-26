using UnityEngine;

public class Library_Manager : MonoBehaviour
{
    [SerializeField] InArea inArea_feather;

    void Start()
    {
        inArea_feather.enabled =
        !Map2Save.Instance.feather2;
    }

    public void GetFeath()
    {
        MyData.Instance.feather++;
        Map2Save.Instance.feather2 = true;
    }

    public void Mob1()
    {

    }
    
    public void Mob2()
    {
        
    }
}
