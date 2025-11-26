using UnityEngine;
using UnityEditor;
public class UIManager : MonoBehaviour
{
    // singleton instance
    private static UIManager instance;
    public static UIManager Instance
    {
        get
        {
            if (instance == null) instance = new UIManager();
            return instance;
        }
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public GameObject pauseMenu;

    public GameObject gMenus, gOptions;

    public void GoToMenu()
    {
        state = 1;
        gMenus.SetActive(true);
        gOptions.SetActive(false);
    }
    public void GoToOption()
    {
        state = 2;
        gMenus.SetActive(false);
        gOptions.SetActive(true);
    }

    int state = 0;//0-> 완전 종료 1-> 메인메뉴 2->옵션
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            switch (state)
            {
                case 0:
                    state = 1;
                    Time.timeScale = 0;
                    pauseMenu.SetActive(true);
                    break;
                case 1:
                    state = 0;
                    Time.timeScale = 1;
                    pauseMenu.SetActive(false);
                    break;
                case 2:
                    GoToMenu();
                    break;
            }
        }
    }
    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    public void QuitGame()
    {
        #if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
        #else
            Application.Quit();
        #endif
        Debug.Log("Game is quitting...");
    }
}
