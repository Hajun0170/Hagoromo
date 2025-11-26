using System.Collections;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sequence1 : MonoBehaviour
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
    public GameObject gMe, gLaon;
    public Weed_Shake weed_Shake, tree_shake;
    public Player_Deru player_deru;
    public FadeOut fadeOut;
    bool goNext = true;
    IEnumerator SeqCoroutine()
    {
        yield return null;
        SceneSaver.SaveSceneNumber();
        //도살자,돼지를 잡고 끌고다닌다.
        player_deru.Appear();
        goNext = false;
        yield return new WaitForSeconds(3);
        goNext = true;
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Just two?<br>two?", "slaughter");
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Even Any<br>Magic Stones..", "slaughter");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "I guess..<br>Someone must cursed here.", "slaughter");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Damn,How a terrible day.<br>and Terrible life!", "slaughter");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "I just could hope<br>such a DEUS-EX-MAKINA", "slaughter");
        yield return new WaitUntil(() => i == 5);
        //덤불 부스럭 부스럭
        instance = RuntimeManager.CreateInstance(rustle);
        instance.start();
        weed_Shake.Shake();
        yield return new WaitUntil(() => i == 6);
        instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "?");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Rustle..<br>Rustle...");
        yield return new WaitUntil(() => i == 8);
        //도살자와 라오누 부딫힌다.
        gLaon.LeanMove(new Vector2(3, -2), 0.7f);
        gMe.LeanMoveX(2, 0.7f)
        .setOnComplete(() =>
        {
            Camera_Shake.Instance.Shake();
            instance = RuntimeManager.CreateInstance(bump);
            instance.start();
        });
        yield return new WaitUntil(() => i == 9);
        instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Ouch!!");
        yield return new WaitUntil(() => i == 10);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Eeeh..", "laonnu");
        yield return new WaitUntil(() => i == 11);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "No! I got bump.", "laonnu");
        yield return new WaitUntil(() => i == 12);
        //칼을 세운다
            instance = RuntimeManager.CreateInstance(sword_in);
            instance.start();
        gMe.GetComponent<Player_Animation>().UpdateState(5);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Who?");
        yield return new WaitUntil(() => i == 13);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "....", "laonnu");
        yield return new WaitUntil(() => i == 14);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Woow!!", "laonnu");
        yield return new WaitUntil(() => i == 15);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Uh..Ah..I,I,<br>I'm innocent one.", "laonnu");
        yield return new WaitUntil(() => i == 16);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Are you sure <br>I trust your words?");
        yield return new WaitUntil(() => i == 17);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Umm..<br>Yeah");
        yield return new WaitUntil(() => i == 18);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Hey!<br>Where do you belong.");
        yield return new WaitUntil(() => i == 19);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "You must answer.", "slaughter");
        yield return new WaitUntil(() => i == 20);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Ahem!");
        yield return new WaitUntil(() => i == 21);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "I'm goddess of music<br>from sky the tree.", "laonnu");
        yield return new WaitUntil(() => i == 22);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "...");
        yield return new WaitUntil(() => i == 23);
        //꿀밤을 때린다
            instance = RuntimeManager.CreateInstance(ggang);
            instance.start();
        Camera_Shake.Instance.Shake();
        yield return new WaitUntil(() => i == 24);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Ouch!<br>How dare you did it?");
        yield return new WaitUntil(() => i == 25);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Even the Same point!");
        yield return new WaitUntil(() => i == 26);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "I was not wrong.");
        yield return new WaitUntil(() => i == 27);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Let's go to the <br>BUGYOU-SHO,Little.");
        yield return new WaitUntil(() => i == 28);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Hey,You Know that?");
        yield return new WaitUntil(() => i == 29);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "I cannot take it<br>anymore!", "laonnu");
        yield return new WaitUntil(() => i == 30);
            instance = RuntimeManager.CreateInstance(magic);
            instance.start();
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Wryyyy!!!");
        Camera.main.transform.LeanMoveX(-3, 0.5f);
        gMe.LeanMoveX(-6.17f, 0.5f)
        .setOnComplete(() =>
        {
            tree_shake.Shake();
            instance = RuntimeManager.CreateInstance(bump);
            instance.start();
        }
        );
        yield return new WaitUntil(() => i == 31);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "This Incredible<br>power..");
        yield return new WaitUntil(() => i == 32);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "HA-HA!");
        yield return new WaitUntil(() => i == 33);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "You,<br>man-morphed<br>KAIJU?");
        yield return new WaitUntil(() => i == 34);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "HEY! HEY!", "laonnu");
        yield return new WaitUntil(() => i == 35);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "(...)", "slaughter");
        yield return new WaitUntil(() => i == 36);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "(the stigma..)", "slaughter");
        yield return new WaitUntil(() => i == 37);
        //칼소리
            instance = RuntimeManager.CreateInstance(sword_meele);
            instance.start();
        yield return new WaitUntil(() => i == 38);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "!!", "laonnu");
        yield return new WaitUntil(() => i == 39);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "What's wrong<br>with you?!", "laonnu");
        yield return new WaitUntil(() => i == 40);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Please forgive me..", "slaughter");
        yield return new WaitUntil(() => i == 41);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Please<br>Please<br>Please..", "slaughter");
        yield return new WaitUntil(() => i == 42);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Ibu Hamrahot Nvut.", "laonnu");
        yield return new WaitUntil(() => i == 43);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "..?", "slaughter");
        yield return new WaitUntil(() => i == 44);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "曽奈多,<br>安者礼尓<br>木乃下乎<br>左万与不<br>者与.", "laonnu");
        yield return new WaitUntil(() => i == 45);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Yikes!", "slaughter");
        yield return new WaitUntil(() => i == 46);
        Dialogue.Instance.HideDialogue();
        //숲으로 도망감
        player_deru.DisAppear();
        goNext = false;
        yield return new WaitForSeconds(4);
        goNext = true;
        gLaon.LeanMoveX(-21, 1.5f);
        yield return new WaitUntil(() => i == 47);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "You can't High Lang,<br>Right?", "laonnu");
        yield return new WaitUntil(() => i == 48);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "...", "slaughter");
        yield return new WaitUntil(() => i == 49);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "What's your name?", "laonnu");
        yield return new WaitUntil(() => i == 50);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "I have <br>no name.<br>Sir.");
        yield return new WaitUntil(() => i == 51);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Hmm..");
        yield return new WaitUntil(() => i == 52);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "(Cathing Breath)", "laonnu");
        yield return new WaitUntil(() => i == 53);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "I'm going to<br>forgive you<br>by my authority.", "laonnu");
        yield return new WaitUntil(() => i == 54);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Then YOU<br>should pay with..", "laonnu");
        yield return new WaitUntil(() => i == 55);
        gMe.GetComponent<Player_Animation>().UpdateState(1, 0);
        yield return new WaitForSeconds(0.1f);
        gMe.GetComponent<Player_Animation>().UpdateState(0, 0);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "With?<br>With What?");
        yield return new WaitUntil(() => i == 56);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Being My Friend.", "laonnu");
        yield return new WaitUntil(() => i == 57);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Sir,<br>Pardon me?", "slaughter");
        yield return new WaitUntil(() => i == 58);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Be My Friend.", "laonnu");
        yield return new WaitUntil(() => i == 59);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Just..<br>Just like that?");
        yield return new WaitUntil(() => i == 60);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Ha..<br>HAHAHA!");
        yield return new WaitUntil(() => i == 61);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "This is<br>Obviously Strange.", "slaughter");
        yield return new WaitUntil(() => i == 62);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Hey,I'm not<br>strange one!");
        yield return new WaitUntil(() => i == 63);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Do you<br>Hate me?", "laonnu");
        yield return new WaitUntil(() => i == 64);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "No.<br>Of course not.", "slaughter");
        yield return new WaitUntil(() => i == 65);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "(shit.<br>What a nightmare.)", "slaughter");
        yield return new WaitUntil(() => i == 66);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "So,What's<br>your order<br>Lord?");
        yield return new WaitUntil(() => i == 67);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "No<br>Honorific!", "laonnu");
        yield return new WaitUntil(() => i == 68);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "We are friend.<br>We are.", "laonnu");
        yield return new WaitUntil(() => i == 69);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Wha..What's<br>your order<br>..dude?");
        yield return new WaitUntil(() => i == 70);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "...");
        yield return new WaitUntil(() => i == 71);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Let's have a meal<br>By the way.");
        yield return new WaitUntil(() => i == 72);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Then,I have meat<br>out of..");
        yield return new WaitUntil(() => i == 73);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Out of?");
        yield return new WaitUntil(() => i == 74);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "a pig-morphed<br>KAIJU.");
        yield return new WaitUntil(() => i == 75);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "Eew,<br>Put it away!");
        yield return new WaitUntil(() => i == 76);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Never enough<br>to fill stomach..<br>I got it.");
        yield return new WaitUntil(() => i == 77);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Uhh..<br>Wait.");
        yield return new WaitUntil(() => i == 78);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "Bluish <br>appearance..");
        yield return new WaitUntil(() => i == 79);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "And cheerful<br>Character<br>Uncommon in gods..");
        yield return new WaitUntil(() => i == 80);
        Dialogue.Instance.ShowDialogue(gMe.transform.position + Vector3.up, "It's you.<br>Laonnu.");
        yield return new WaitUntil(() => i == 81);
        Dialogue.Instance.ShowDialogue(gLaon.transform.position + Vector3.up, "No!<br>I just have no<br>Tolerance!");
        yield return new WaitUntil(() => i == 82);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "...Eeh?<br>How did you<br>get that?", "laonnu");
        yield return new WaitUntil(() => i == 83);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "my ARUJIDONO<br>serves you.", "slaughter");
        yield return new WaitUntil(() => i == 84);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "It might be<br>a fate!", "slaughter");
        yield return new WaitUntil(() => i == 85);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Uh..<br>But God does not<br>submit to fate..", "slaughter");
        yield return new WaitUntil(() => i == 86);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Then What should I<br>call it by..", "slaughter");
        yield return new WaitUntil(() => i == 87);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "It's Fine.", "laonnu");
        yield return new WaitUntil(() => i == 88);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "I'm not a god<br>anymore..", "laonnu");
        yield return new WaitUntil(() => i == 89);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Hey,<br>What?", "slaughter");
        yield return new WaitUntil(() => i == 90);
        gLaon.GetComponent<SpriteRenderer>().flipX = true;
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "Look!<br>There is Human's town!", "laonnu");
        yield return new WaitUntil(() => i == 91);
        Dialogue.Instance.ShowDialogueWithFace(gLaon.transform.position + Vector3.up, "I want to eat<br>a..Castella?<br>I heard it's sweet!", "laonnu");
        yield return new WaitUntil(() => i == 92);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "...", "slaughter");
        yield return new WaitUntil(() => i == 93);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Okay.", "slaughter");
        yield return new WaitUntil(() => i == 94);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "By my side.", "slaughter");
        yield return new WaitUntil(() => i == 95);
        fadeOut.DoFadeOut();
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("Seq2");
    }
    EventInstance instance;
    public EventReference ggang, bump, sword_in, magic,rustle,sword_meele;
}
