using UnityEngine;

public class Pulser_Pulse : MonoBehaviour
{
    private static Pulser_Pulse instance;

    public static Pulser_Pulse Instance
    {
        get
        {
            if (instance == null) instance = FindFirstObjectByType<Pulser_Pulse>();
            return instance;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    SpriteRenderer sr;
    float pulse = 0.5f;
    public bool isHarmony = false;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        LeanTween.value(0, 1, pulse).setOnUpdate((float t) =>
        {
            sr.color = new Color(1, 1, 1, t);
            isHarmony = (Mathf.Abs(1 - t) < 0.2f);
        }
        ).setLoopPingPong();
    }
}
