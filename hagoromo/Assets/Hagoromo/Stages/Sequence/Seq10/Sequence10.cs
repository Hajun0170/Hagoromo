using System.Collections;
using System.Reflection;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sequence10 : MonoBehaviour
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
    public GameObject gMe, gLaon, gWitch, gEndpanel;
    bool goNext = true;
    IEnumerator SeqCoroutine()
    {
        yield return null;
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "Hey<br>Laonnu.", "wop");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "Why?", "laonnu");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "Did you<br>intend to<br>be a human?", "wop");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "I did.<br>In past.", "laonnu");
        goNext = false;
        yield return new WaitForSeconds(1);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "I'm sorry.", "laonnu");
        yield return new WaitUntil(() => i == 5);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "You?", "wop");
        yield return new WaitUntil(() => i == 6);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "Sis,I know<br>Who you are.", "laonnu");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "So I did it<br>on purpose.", "laonnu");
        yield return new WaitUntil(() => i == 8);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "You're<br>so weak in<br>such performance.", "wop");
        yield return new WaitUntil(() => i == 9);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "(Sis?)");
        yield return new WaitUntil(() => i == 10);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "By the way,", "laonnu");
        yield return new WaitUntil(() => i == 11);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "I totally<br>lost interest<br>such things like-", "laonnu");
        yield return new WaitUntil(() => i == 12);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "God,Human<br>Blah blah blah..", "laonnu");
        yield return new WaitUntil(() => i == 13);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "Rather,<br>I found more<br>interesting one.", "laonnu");
        yield return new WaitUntil(() => i == 14);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "You did?<br>How nice.", "wop");
        yield return new WaitUntil(() => i == 15);
        goNext = false;
        Dialogue.Instance.HideDialogue();
        yield return new WaitForSeconds(1);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "...<br>Wait.", "wop");
        yield return new WaitUntil(() => i == 16);
        gLaon.LeanMoveX(16, 2);
        goNext = false;
        yield return new WaitForSeconds(2);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "I guess<br>I'll just make<br>a blanket<br>out of this", "laonnu");
        yield return new WaitUntil(() => i == 17);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "You can go.", "laonnu");
        yield return new WaitUntil(() => i == 18);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "Huh,<br>Do it yourself.", "wop");
        yield return new WaitUntil(() => i == 19);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "But you<br>will regret!", "wop");
        yield return new WaitUntil(() => i == 20);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "Are you regretting<br>living with<br>your uncle?", "laonnu");
        yield return new WaitUntil(() => i == 21);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "Are you regretting<br>living with<br>your uncle?", "laonnu");
        yield return new WaitUntil(() => i == 22);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position
        + Vector3.up, "What do you think?", "wop");
        yield return new WaitUntil(() => i == 23);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "Oh,I gonna told him!", "laonnu");
        goNext = false;
        yield return new WaitForSeconds(1);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position
        + Vector3.up, "Are you okay<br>without HAGOROMO?", "slaughter");
        yield return new WaitUntil(() => i == 24);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position
        + Vector3.up, "Yes.To enjoy<br>a party<br>for a moment.", "laonnu");
        yield return new WaitUntil(() => i == 25);
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position
        + Vector3.up, "Oh.", "slaughter");
        yield return new WaitUntil(() => i == 26);
        yield return new WaitForSeconds(3);
        endingInst = RuntimeManager.CreateInstance(endingRef);
        endingInst.start();
        Time.timeScale = 0;
        //29.2
        Camera.main.transform.LeanMoveX(29.2f, 2)
        .setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(10);
        gEndpanel.SetActive(true);
    }
    public EventReference endingRef;
    EventInstance endingInst;
}