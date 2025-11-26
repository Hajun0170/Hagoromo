using System.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Sequence3 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int i = 0;
    void Start()
    {
        player_camera.enabled = false;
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
    public GameObject gMe, gLaon, gplayersleep,pulser;
    public Player_Animation player_animation;
    // public Player_Command player_command;
    public Player_Move player_move;
    public Player_Command player_command;
    public Laonnu_Fly laonnu_Fly;
    public Laonnu_Following laonnu_Following;
    public Player_Camera player_camera;
    public FadeOut fadeOut;
    bool goNext = true;
    IEnumerator SeqCoroutine()
    {
        player_animation.enabled = false;
        player_move.enabled = false;
        player_command.enabled = false;
        laonnu_Fly.enabled = false;
        laonnu_Following.enabled = false;
        yield return null;
        SceneSaver.SaveSceneNumber();
        yield return new WaitUntil(() => i == 1);
        goNext = false;
        Camera.main.transform.LeanMoveY(0, 1);
        LeanTween.value(2.31f, 5, 1)
        .setOnUpdate((float t) =>
        {
            Camera.main.orthographicSize = t;
        });
        yield return new WaitForSeconds(1);
        goNext = true;
        yield return new WaitUntil(() => i == 2);
        gplayersleep.SetActive(false);
        gMe.SetActive(true);
        goNext = false;
        gMe.GetComponent<SpriteRenderer>().flipX = true;
        yield return new WaitForSeconds(1);
        gMe.GetComponent<SpriteRenderer>().flipX = false;
        yield return new WaitForSeconds(1);
        gMe.GetComponent<SpriteRenderer>().flipX = true;
        yield return new WaitForSeconds(1);
        gMe.GetComponent<SpriteRenderer>().flipX = false;
        yield return new WaitForSeconds(1);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Finally, Awake", "laonnu");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "What is this Place?", "slaughter");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "You were struck <br>by that witch’s <br>attack and died.", "laonnu");
        yield return new WaitUntil(() => i == 5);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Then why am <br>I still alive?", "slaughter");
        yield return new WaitUntil(() => i == 6);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "I put my power<br> into you.", "laonnu");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Because of that, <br>your life isn’t in danger…", "laonnu");
        yield return new WaitUntil(() => i == 8);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "But from now on, <br> you will NEVER be able to<br> kill again.", "laonnu");
        yield return new WaitUntil(() => i == 9);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "What?", "slaughter");
        yield return new WaitUntil(() => i == 10);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Don’t lie to me.", "slaughter");
        yield return new WaitUntil(() => i == 11);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "It’s not a lie.", "laonnu");
        yield return new WaitUntil(() => i == 12);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Want to try<br> strangling me?", "laonnu");
        yield return new WaitUntil(() => i == 13);
        Dialogue.Instance.HideDialogue();
        goNext = false;
        Vector3 originalPos = gLaon.transform.position;

        LeanTween.cancel(gLaon);
        var seq = LeanTween.sequence();
        seq.append(
            LeanTween.move(gLaon, gMe.transform.position + Vector3.up * 0.5f, 0.5f)
                     .setEase(LeanTweenType.easeInOutSine)
                     .setIgnoreTimeScale(true)
        );
        seq.append(1.0f); // ← 텀
        seq.append(
            LeanTween.move(gLaon, originalPos, 0.5f)
                     .setEase(LeanTweenType.easeInOutSine)
                     .setIgnoreTimeScale(true)
        );
        yield return new WaitForSeconds(1);
        goNext = true;
        yield return new WaitUntil(() => i == 14);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "See?", "laonnu");
        yield return new WaitUntil(() => i == 15);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Then what should<br> I do now?", "slaughter");
        yield return new WaitUntil(() => i == 16);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "My power is the ability <br>to control the <br>rhythm of this world.", "laonnu");
        yield return new WaitUntil(() => i == 17);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "If you chant these spells <br>in time with the beat,", "laonnu");
        yield return new WaitUntil(() => i == 18);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "You can use <br>that power.", "laonnu");
        yield return new WaitUntil(() => i == 19);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "I’ve written training menus<br> all over this place.", "laonnu");
        yield return new WaitUntil(() => i == 20);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "So go around and<br> practice a bit.", "laonnu");
        yield return new WaitUntil(() => i == 21);
        Dialogue.Instance.HideDialogue();

        // fadeOut.DoFadeOut();
        yield return new WaitForSeconds(2);
        player_animation.enabled = true;
        player_move.enabled = true;
        laonnu_Fly.enabled = true;
        laonnu_Following.enabled = true;
        player_camera.enabled = true; ;
        player_command.enabled = true;
        pulser.SetActive(true);
        // SceneManager.LoadScene("Seq4");

    }
}
