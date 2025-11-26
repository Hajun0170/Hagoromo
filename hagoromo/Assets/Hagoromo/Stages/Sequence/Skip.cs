using UnityEngine;
using UnityEngine.SceneManagement;

public class Skip : MonoBehaviour
{
    public void DoSkip(string name)
    {
        SceneManager.LoadScene(name);
    }
}
