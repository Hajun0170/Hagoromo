using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
public class Dialogue_Selector : MonoBehaviour
{
    public UnityEvent listener;
    TMPro.TMP_Text text;
    public void Init(Selector_Object data)
    {
        listener = data.event_;
        text = transform.GetChild(0).GetComponent<TMPro.TMP_Text>();
        text.text = data.label;
    }
    void OnMouseDown()
    {
        if (listener != null) listener.Invoke();
    }
}
