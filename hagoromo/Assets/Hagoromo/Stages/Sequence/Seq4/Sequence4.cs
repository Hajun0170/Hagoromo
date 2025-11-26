using System.Collections;
using System.Reflection;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sequence4 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int i = 0;
    void Start()
    {
        StartCoroutine(SeqCoroutine());
    }

    float time_limit = 0.5f;
    float time = 0;
    void Update()
    {
        if (time > 0) time -= Time.unscaledDeltaTime;
        if (time < 0) time = 0;
        if (Input.GetKeyDown(KeyCode.S) && time <= 0 && goNext)
        {
            i++;
            time = time_limit;
        }
    }
    //Actors
    public GameObject gMe, gLaon, gCrawler;
    public FadeOut fadeOut;
    bool goNext = true;
    IEnumerator SeqCoroutine()
    {
        yield return null;
        SceneSaver.SaveSceneNumber();
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up
        , "Why did you<br>come down to<br>earth?");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up,
        "I killed a god.", "laonnu");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up
        , "Really?");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up
        , "Conspiracy.");
        yield return new WaitUntil(() => i == 5);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up
        , "God of joy.<br>She was the one.");
        yield return new WaitUntil(() => i == 6);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up
        , "And..");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up
        , "There's the shrine.");
        yield return new WaitUntil(() => i == 8);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up
        , "Shrine of pain.");
        yield return new WaitUntil(() => i == 9);
        Dialogue.Instance.ShowDialogueWithFace
        (gCrawler.transform.position + Vector3.up
        , "Miss Laonnu?", "crawler");
        gLaon.GetComponent<SpriteRenderer>().flipX = true;
        yield return new WaitUntil(() => i == 10);
        Dialogue.Instance.ShowDialogueWithFace
        (gCrawler.transform.position + Vector3.up
        , "I’ve heard<br>what happened.", "crawler");
        yield return new WaitUntil(() => i == 11);
        Dialogue.Instance.ShowDialogueWithFace
        (gCrawler.transform.position + Vector3.up
        , "Come in.", "crawler");
        yield return new WaitUntil(() => i == 12);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up
        , "Yes.");
        yield return new WaitUntil(() => i == 13);
        fadeOut.DoFadeOut();
        yield return new WaitForSeconds(2);
        //보스방 이동
        SceneManager.LoadScene("BossTest");
    }
}