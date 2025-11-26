using UnityEngine;
using UnityEngine.SceneManagement;
public class Torii : MonoBehaviour
{
    public int sceneNumber;
    InArea inArea;
    GameObject circle;
    void Start()
    {
        circle = transform.GetChild(0).gameObject;
        inArea = GetComponent<InArea>();
    }

    void Update()
    {
        circle.SetActive(inArea.inArea);
        if (inArea.inArea && Input.GetKeyDown(KeyCode.S))
        {
            LeanTween.cancelAll();
            SceneManager.LoadScene(sceneNumber);
        }
    }
}
