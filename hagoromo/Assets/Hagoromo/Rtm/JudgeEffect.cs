using UnityEngine;

public class JudgeEffect : MonoBehaviour
{
    private static JudgeEffect instance;
    public static JudgeEffect Instance
    {
        get
        {
            if (instance == null) instance = FindFirstObjectByType<JudgeEffect>();
            return instance;
        }
    }
    public RectTransform effect_perfect,effect_normal,effect_miss;
    public void DoEffect(int judge)
    {
        switch (judge)
        {
            case -1:
                effect_perfect.gameObject.SetActive(false);
                effect_normal.gameObject.SetActive(false);
                effect_miss.gameObject.SetActive(true);
                break;
            case 0:
                effect_perfect.gameObject.SetActive(false);
                effect_normal.gameObject.SetActive(true);
                effect_miss.gameObject.SetActive(false);
                break;
            case 1:
                effect_perfect.gameObject.SetActive(true);
                effect_normal.gameObject.SetActive(false);
                effect_miss.gameObject.SetActive(false);
                break;
        }
    }
}
