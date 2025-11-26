using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSaver
{
    public static void SaveSceneNumber()
    {
        MyData.Instance.sceneNumber = SceneManager.GetActiveScene().buildIndex;
        MyData_Saver.Save();
    }
}
