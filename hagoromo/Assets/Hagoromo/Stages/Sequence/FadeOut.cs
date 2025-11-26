using UnityEngine;
public class FadeOut : MonoBehaviour
{
    UnityEngine.UI.Image img;
    void Start()
    {
        img = GetComponent<UnityEngine.UI.Image>();
    }
    float fadeout_time = 1;
    public void DoFadeOut()
    {
        LeanTween.value(0, 1, 1)
        .setOnUpdate((float t)=>img.color=new Color(0,0,0,t));
    }
}
