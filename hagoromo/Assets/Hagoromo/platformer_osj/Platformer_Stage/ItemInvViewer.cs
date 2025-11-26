using UnityEngine;

public class ItemInvViewer : MonoBehaviour
{
    GameObject gviewr_parent;
    public TMPro.TMP_Text tfeath, tgoddess, tevid;

    private static ItemInvViewer instance;

    public static ItemInvViewer Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<ItemInvViewer>();
            }
            return instance;
        }
    }
    public void UpdateTexts()
    {
        if (gviewr_parent.activeSelf)
        {
            tfeath.text = $"x{MyData.Instance.feather}";
            tgoddess.text = $"x{MyData.Instance.goddess}";
            tevid.text = $"x{MyData.Instance.evidence}";
        }
    }
    void Start()
    {
        gviewr_parent = transform.GetChild(0).gameObject;
        UpdateTexts();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            gviewr_parent.SetActive(!gviewr_parent.activeSelf);
            if (gviewr_parent.activeSelf)
            {
                UpdateTexts();
            }
        }
    }
}
