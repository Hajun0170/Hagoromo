using UnityEngine;

public class Shake : MonoBehaviour
{
    public float duration = 0.5f;  // 흔들리는 시간
    public float strength = 0.2f;  // 흔들림 세기
    public int vibrato = 10;       // 진동 횟수

    Vector3 originalPos;

    void Start()
    {
        originalPos = transform.localPosition;
    }

    public void Shaking()
    {
        LeanTween.moveLocalX(gameObject, originalPos.x + strength, duration / (vibrato * 2))
                 .setLoopPingPong(vibrato)
                 .setOnComplete(() =>
                 {
                     transform.localPosition = originalPos; // 원래 위치로 복귀
                 });
    }
}
