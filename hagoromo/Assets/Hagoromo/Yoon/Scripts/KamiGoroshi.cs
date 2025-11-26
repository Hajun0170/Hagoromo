using UnityEngine;

public class KamiGoroshi : MonoBehaviour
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
            Map1Save.Instance.evidence = true; // Mark the KamiGoroshi as completed
            Map1Save_Saver.Save(); // Save the state
            enabled = false;
            gameObject.SetActive(false);
        }
    }
}
