using UnityEngine;

public class Restarter : MonoBehaviour
{
    InArea inArea;
    private void Start()
    {
        inArea = GetComponent<InArea>();
    }
    void Update()
    {
        if (inArea.inArea)
        {
            MyData.Instance.hp = 0;
            LeanTween.cancelAll();
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}
