using System.Collections.Generic;
using UnityEngine;

public class Tree_Gimic : MonoBehaviour
{
    public List<GameObject> items = new List<GameObject>();
    InArea inArea;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inArea = GetComponent<InArea>();
    }
    int i = 0;
    // Update is called once per frame
    void Update()
    {
        if (inArea.inArea && Input.GetKeyDown(KeyCode.S))
        {
            if (i == items.Count)
            {
                //Mimic
                enabled = false;
            }
            else
            {
                var obj = Instantiate(items[i]);
                obj.transform.position = transform.position;
                i++;
            }
        }
    }
}
