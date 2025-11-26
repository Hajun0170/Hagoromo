using UnityEngine;
using UnityEngine.SceneManagement;

public class Player_Nakha : MonoBehaviour
{
    public float Nakha_Y = -30;
    void Update()
    {
        if (transform.position.y <Nakha_Y)
        {
            LeanTween.cancelAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
