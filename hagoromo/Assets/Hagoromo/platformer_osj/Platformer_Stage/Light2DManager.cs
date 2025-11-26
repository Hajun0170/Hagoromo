using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Light2DManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var lights = FindObjectsByType<Light2D>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var item in lights)
        {
            item.gameObject.SetActive(false);
        }
        lights[0].gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
