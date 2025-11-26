using UnityEngine;

public class Sahae : MonoBehaviour
{
    void Start()
    {
        gameObject.SetActive(!Map2Save.Instance.sahae);
    }
    [SerializeField] GameObject pItemEffect;
    public void GetSahae()
    {

        var obj = Instantiate(pItemEffect);
        obj.transform.position = transform.position;

        enabled = false;
        gameObject.SetActive(false);
    }
}
