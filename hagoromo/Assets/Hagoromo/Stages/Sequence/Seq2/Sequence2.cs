using System.Collections;
using System.Reflection;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sequence2 : MonoBehaviour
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
    public GameObject gMe, gLaon, gWitch;
    public Weed_Shake weed_Shake, tree_shake;
    public Player_Deru player_deru;
    public FadeOut fadeOut;
    bool goNext = true;
    IEnumerator SeqCoroutine()
    {
        yield return null;
        SceneSaver.SaveSceneNumber();
        goNext = false;
        yield return new WaitForSeconds(1);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up, "Anyway,<br>How long<br>have you been here for?", "slaughter");
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "Almost 3 months<br>I know.", "laonnu");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "(for 3 months..)");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "Then, How could <br>you live<br>while starving?");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up, "God never<br>feels hunger.");
        goNext = false;
        //꼬르륵 소리
        yield return new WaitForSeconds(1);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up, "..Some ONIGIRIs?", "slaughter");
        yield return new WaitUntil(() => i == 5);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "Would you?", "laonnu");
        goNext = false;
        //오니기리 먹는 소리
        yield return new WaitForSeconds(2);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "so,where you<br>reside in?", "laonnu");
        yield return new WaitUntil(() => i == 6);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "Uh..little town<br> of suburb.");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up, "Alone?");
        yield return new WaitUntil(() => i == 8);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "Ye.eah..");
        yield return new WaitUntil(() => i == 9);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "Oh,That's awful", "laonnu");
        yield return new WaitUntil(() => i == 10);
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up, "Actually, I had <br>little sister<br>just 3 months ago.", "slaughter");
        yield return new WaitUntil(() => i == 11);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "but she got lost<br>with no footprints.");
        yield return new WaitUntil(() => i == 12);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "That is so..", "laonnu");
        yield return new WaitUntil(() => i == 13);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "I'm okay.okay<br>She must be fine.");
        yield return new WaitUntil(() => i == 14);
        //라오누 얼굴
        RuntimeManager.CreateInstance(pa);
        yield return new WaitUntil(() => i == 15);
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up, "Wha..What are you<br>trying to do?", "slaughter");
        yield return new WaitUntil(() => i == 16);
        RuntimeManager.CreateInstance(papa);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "ONI-CHAN!<br>Let’s play!", "laonnu");
        yield return new WaitUntil(() => i == 17);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "What?");
        yield return new WaitUntil(() => i == 18);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "(Please notice it.<br> dumbass!)", "laonnu");
        yield return new WaitUntil(() => i == 19);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up, "Ung? Something’s wrong?<br>ONI-CHAN?");
        yield return new WaitUntil(() => i == 20);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "Hey. Look at<br>that weird.");
        yield return new WaitUntil(() => i == 21);
        Dialogue.Instance.HideDialogue();
        goNext = false;
        //고마 등장
        RuntimeManager.CreateInstance(magic).start();
        Camera.main.transform.LeanMoveX(7.9f, camera_time);
        yield return new WaitForSeconds(camera_time);
        goNext = true;
        yield return new WaitUntil(() => i == 22);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "Finally<br>got used to humans,<br> you retard", "wop");
        yield return new WaitUntil(() => i == 23);
        goNext = false;
        Camera.main.transform.LeanMoveX(-4.32f, camera_time_2);
        yield return new WaitForSeconds(camera_time_2);
        goNext = true;
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up, "???");
        yield return new WaitUntil(() => i == 24);
        Camera.main.transform.LeanMoveX(0.55f, camera_time / 2);
        gWitch.transform.LeanMoveX(7.31f, camera_time / 2);
        yield return new WaitForSeconds(camera_time / 2);
        yield return new WaitUntil(() => i == 25);
        gLaon.GetComponent<SpriteRenderer>().flipX = true;
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "Blacky..!!", "laonnu");
        yield return new WaitUntil(() => i == 26);
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up, "You say,<br>me?", "slaughter");
        yield return new WaitUntil(() => i == 27);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "Uh,Would you<br>get out of here?", "laonnu");
        yield return new WaitUntil(() => i == 28);
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up, "Umm..Okay.", "slaughter");
        var anim = gMe.GetComponent<Player_Animation>();
        anim.UpdateState(-1, 0);
        gMe.transform.LeanMoveX(-10, 1);
        goNext = false;
        yield return new WaitForSeconds(1);
        goNext = true;
        yield return new WaitUntil(() => i == 29);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "What's <br>the point.", "laonnu");
        yield return new WaitUntil(() => i == 30);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "Nothing<br>Special,", "wop");
        yield return new WaitUntil(() => i == 31);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "You know,<br>Today you have<br>last judgement.", "wop");
        yield return new WaitUntil(() => i == 32);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "Yes.", "laonnu");
        yield return new WaitUntil(() => i == 33);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "Do you really<br>want to live and die<br>as mortal being?", "wop");
        yield return new WaitUntil(() => i == 34);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "I’m sorry but<br>I’m not your concern.", "laonnu");
        yield return new WaitUntil(() => i == 35);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "Ha..Why are you<br>always like!", "wop");
        yield return new WaitUntil(() => i == 36);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "I told my husband.<br>so,take care of it.", "wop");
        yield return new WaitUntil(() => i == 37);
        Dialogue.Instance.ShowDialogueWithFace
        (gLaon.transform.position + Vector3.up, "GET OFF<br>Mrs.Witch", "laonnu");
        //약간 들썩임
        yield return new WaitUntil(() => i == 38);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "Oh damn it.", "wop");
        yield return new WaitUntil(() => i == 39);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "you DIE here.", "wop");
        yield return new WaitUntil(() => i == 40);
        Dialogue.Instance.ShowDialogueWithFace
        (gWitch.transform.position + Vector3.up, "you are seriously<br>not qualified to 2nd!", "wop");
        goNext = false;
        yield return new WaitForSeconds(1);
        //고마, 공격
        //도살자, 막음
        RuntimeManager.CreateInstance(sword_meele).start();
        gMe.GetComponent<Player_Animation>().UpdateState(1, 0);
        gMe.LeanMove(new Vector3(6, 0), 0.3f)
        .setOnComplete(() =>
        {
            goNext = true;
            Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Blacky! No!");
        });
        yield return new WaitUntil(() => i == 41);
        fadeOut.DoFadeOut();
        yield return new WaitForSeconds(4);
        SceneManager.LoadScene("Seq3Tuto");
    }
    float camera_time = 1.5f;
    float camera_time_2 = 0.1f;
    EventInstance instance;
    public EventReference magic, sword_meele,pa,papa;
}
