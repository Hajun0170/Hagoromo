using System.Collections;
using UnityEngine;

public class Camera_Shake : MonoBehaviour
{
    Vector3 origin;
    void Start()
    {
        origin = transform.position;
    }
    private static Camera_Shake instance;

    public static Camera_Shake Instance
    {
        get
        {
            if (instance == null) instance = FindFirstObjectByType<Camera_Shake>();
            return instance;
        }
    }
    public void Shake()
    {
        StartCoroutine(Shake_Coroutine());
    }
    float x_range = 0.2f, y_range = 0.05f;
    IEnumerator Shake_Coroutine()
    {
        origin = transform.position;
        for (int i = 0; i < 10; i++)
        {
            float x = Random.Range(-x_range, x_range);
            float y = Random.Range(-y_range, y_range);
            transform.LeanMove(origin + new Vector3(x, y, 0), 0.05f);
            yield return new WaitForSeconds(0.05f);
        }
        transform.position = origin;
    }
}
