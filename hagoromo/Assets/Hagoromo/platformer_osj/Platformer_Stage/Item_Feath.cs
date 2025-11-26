using UnityEngine;

public class Item_Feath : MonoBehaviour
{
    InArea inArea;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inArea = GetComponent<InArea>();
    }

    [SerializeField] GameObject pItemEffect;
    // Update is called once per frame
    void Update()
    {
        if (inArea.inArea)
        {
            
            var obj = Instantiate(pItemEffect);
            obj.transform.position = transform.position;
            MyData.Instance.feather++;
            enabled = false;
            gameObject.SetActive(false);
        }
    }
}
