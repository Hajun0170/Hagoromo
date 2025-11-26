using UnityEngine;

public class Hagoromo_Brick : MonoBehaviour
{
    [SerializeField] Weed_Shake shaker;
    [SerializeField] GameObject feather;
    public void Do()
    {
        shaker.Shake();
        if (!MyData.Instance.startFeather)
        {
            MyData.Instance.startFeather = true;
            MyData_Saver.Save();
            feather.SetActive(true);
        }
    }
}
