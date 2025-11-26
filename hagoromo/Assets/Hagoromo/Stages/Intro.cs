using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Intro : MonoBehaviour
{
    public List<MonoBehaviour> toEnable = new List<MonoBehaviour>();

    public GameObject gPrompt;
    // Update is called once per frame

    [SerializeField] Torii torii_loadGame;
    void Start()
    {
        if (MyData.Instance.sceneNumber>-1)
        {
            torii_loadGame.sceneNumber = MyData.Instance.sceneNumber;
        }
        else
        {
            torii_loadGame.gameObject.SetActive(false);
        }
    }
    void Update()
    {
        if (Input.anyKeyDown)
        {
            gPrompt.SetActive(false);
            foreach (var item in toEnable)
            {
                item.enabled = true;
            }
        }
    }
}
