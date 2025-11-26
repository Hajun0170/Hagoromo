using TMPro;
using UnityEngine;

public class Stat_Viewr : MonoBehaviour
{
    TMPro.TMP_Text tmpText;
    void Start()
    {
        tmpText = GetComponent<TMPro.TMP_Text>();    
    }

    // Update is called once per frame
    void Update()
    {
        tmpText.text = $"HP:{MyData.Instance.hp}<br>S:{MyData.Instance.goddess}";
    }
}
