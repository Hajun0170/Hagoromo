using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToRtm2 : MonoBehaviour
{
    public void Go()
    {
        StartCoroutine(Coroutine());
    }
    [SerializeField] GameObject d1, d2,gCurtain,gCanvas;
    IEnumerator Coroutine()
    {
        yield return null;
        gCurtain.SetActive(true);
        gCanvas.SetActive(false);
        d1.SetActive(true);
        yield return new WaitForSeconds(2);
        d1.SetActive(false);
        d2.SetActive(true);
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("rtm_game_2");
    }
}
