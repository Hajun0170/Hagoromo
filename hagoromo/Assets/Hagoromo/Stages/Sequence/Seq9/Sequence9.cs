using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sequence9 : MonoBehaviour
{
    int i = 0;
    void Start()
    {
        StartCoroutine(SeqCoroutine());
    }

    float time_limit = 0.5f;
    float time = 0;

    bool goNext = true;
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
    [SerializeField] GameObject gMe, gLaon, gTear, gWitch, gCrawler, gExtra, gWitch2;
    IEnumerator SeqCoroutine()
    {
        yield return null;
        Camera.main.transform.LeanMoveX(0, 1);
        goNext = false;
        yield return new WaitForSeconds(1);
        goNext = true;
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.ShowDialogue
        (gTear.transform.position + Vector3.up,
        "you,the defendant<br>killed victim<br>by stabbing.");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogue
        (gTear.transform.position + Vector3.up,
        "Is that right?");
        yield return new WaitUntil(() => i == 3);
        //Map1 데이터에서 참고
        if (Map1Save.Instance.evidence)
            StartCoroutine(SeqCor2());
        else
            StartCoroutine(SeqCor2_1());


        //눈, 사해문서 없으면 2에서 끝남
    }

    IEnumerator SeqCor2()
    {
        yield return null;
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "Objection!");
        Camera_Shake.Instance.Shake();
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "this dagger<br>could be used<br>for owners<br>themselves.");
        yield return new WaitUntil(() => i == 5);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "so,we defendants<br>suggest that");
        yield return new WaitUntil(() => i == 6);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "this case will be<br>confined for<br>her suicide.");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogue
        (gTear.transform.position + Vector3.up,
        "Is that correct?");
        yield return new WaitUntil(() => i == 8);
        Dialogue.Instance.ShowDialogue
        (gExtra.transform.position + Vector3.up,
        "I guarantee.<br>I'm the maker.");
        yield return new WaitUntil(() => i == 9);
        Dialogue.Instance.ShowDialogue
        (gTear.transform.position + Vector3.up,
        "...No.<br>This is ridiculous!");
        yield return new WaitUntil(() => i == 10);
        if (MyData.Instance.evidence < 3)
        {
        SceneManager.LoadScene("Rtm_UI");
        }
        else StartCoroutine(SeqCor3());
    }

    IEnumerator SeqCor2_1()
    {
        yield return null;
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "No. that is...");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogue
        (gTear.transform.position + Vector3.up,
        "that is?");
        yield return new WaitUntil(() => i == 5);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "No. Nothing.");
        yield return new WaitUntil(() => i == 6);
        Dialogue.Instance.ShowDialogue
        (gWitch.transform.position + Vector3.up,
        "Please deliver it<br>precisely.");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogue
        (gWitch.transform.position + Vector3.up,
        "You’re in <br>a court now.");
        yield return new WaitUntil(() => i == 8);
        Dialogue.Instance.ShowDialogue
        (gTear.transform.position + Vector3.up,
        "defendatns aren’t do<br>reflect on<br>their sin,");
        yield return new WaitUntil(() => i == 9);
        Dialogue.Instance.ShowDialogue
        (gTear.transform.position + Vector3.up,
        "and even they<br>flirted a innocent man<br>to side with them.");
        yield return new WaitUntil(() => i == 10);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "I have <br>objection.");
        yield return new WaitUntil(() => i == 11);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "I was not<br>flirted ever.");
        yield return new WaitUntil(() => i == 12);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "It’s just a <br>distorted<br>declaration");
        yield return new WaitUntil(() => i == 13);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "that suited<br>only for<br>her taste!");
        yield return new WaitUntil(() => i == 14);
        Dialogue.Instance.ShowDialogueWithFace
        (gCrawler.transform.position + Vector3.up,
        "Boy’s right."
        , "crawler");
        yield return new WaitUntil(() => i == 15);
        Dialogue.Instance.ShowDialogueWithFace
        (gCrawler.transform.position + Vector3.up,
        "Rather,<br>she can<br>stop the boy."
        , "crawler");
        yield return new WaitUntil(() => i == 16);
        StartCoroutine(SeqCor3());
    }
    IEnumerator SeqCor3()
    {
        yield return null;
        i = 10;
        Dialogue.Instance.ShowDialogue
        (gWitch.transform.position + Vector3.up,
        "Be Silent.");
        yield return new WaitUntil(() => i == 11);
        Dialogue.Instance.ShowDialogue
        (gWitch.transform.position + Vector3.up,
        "Take a break,<br>and resume<br>after minutes.");

        //Cam:-35.56->0 Me: -40.24->-2.08f Laonnu: -41.7->-3.29
        yield return new WaitUntil(() => i == 12);
        Dialogue.Instance.HideDialogue();
        Camera.main.transform.LeanMoveX(-35.56f, 0);
        gMe.LeanMoveX(-40.24f, 0);
        gLaon.LeanMoveX(-41.7f, 0);
        yield return new WaitUntil(() => i == 13);
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up,
        "I can’t believe"
        , "slaughter");
        yield return new WaitUntil(() => i == 14);
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up,
        "that these guys<br>are really god."
        , "slaughter");
        yield return new WaitUntil(() => i == 15);
        Dialogue.Instance.ShowDialogueWithFace
        (gMe.transform.position + Vector3.up,
        "because mans imitated god."
        , "laonnu");
        yield return new WaitUntil(() => i == 16);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up,
        "So,what you gonna do?");
        yield return new WaitUntil(() => i == 17);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "What do you<br>think about");
        yield return new WaitUntil(() => i == 18);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "god’s<br>weakpoint?");
        yield return new WaitUntil(() => i == 19);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up,
        "Ah..<br>KAMIKOROSHI?");
        yield return new WaitUntil(() => i == 20);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "god is<br>almighty.");
        yield return new WaitUntil(() => i == 21);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "and that’s<br>the weakness one.");
        yield return new WaitUntil(() => i == 22);
        gWitch2.SetActive(true);
        Dialogue.Instance.ShowDialogue
        (gWitch2.transform.position + Vector3.up,
        "Hmm.. It sounds<br>interesting.");
        yield return new WaitUntil(() => i == 23);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up,
        "!");
        yield return new WaitUntil(() => i == 24);
        Dialogue.Instance.ShowDialogue
        (gWitch2.transform.position + Vector3.up,
        "Get in.<br>It resumes.");
        yield return new WaitUntil(() => i == 25);
        //암전
        goNext = false;
        Dialogue.Instance.HideDialogue();
        Camera.main.transform.LeanMoveX(0, 0);
        gMe.LeanMoveX(-2.08f, 0);
        gLaon.LeanMoveX(-3.29f, 0);
        yield return new WaitForSeconds(2);
        goNext = true;
        yield return new WaitUntil(() => i == 26);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "I have somewhat<br>bedrock question.");
        yield return new WaitUntil(() => i == 27);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "Aren’t we<br>doing show?");
        yield return new WaitUntil(() => i == 28);
        Dialogue.Instance.ShowDialogue
        (gTear.transform.position + Vector3.up,
        "How dare you<br>lowly human being..");
        yield return new WaitUntil(() => i == 29);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "Think<br>about it.");
        yield return new WaitUntil(() => i == 30);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "aren’t you guys<br>a god?");
        yield return new WaitUntil(() => i == 31);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "If so,<br>Why do play<br>man’s house<br>unnecessarily!");
        yield return new WaitUntil(() => i == 32);
        Dialogue.Instance.ShowDialogue
        (gExtra.transform.position + Vector3.up + Vector3.left,
        "What’s he saying!");
        yield return new WaitUntil(() => i == 33);
        Dialogue.Instance.ShowDialogue
        (gExtra.transform.position + Vector3.up + Vector3.up,
        "Arrest him up!");
        yield return new WaitUntil(() => i == 34);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "Please gaze on<br>this!");
        Camera_Shake.Instance.Shake();
        gEyeTruth.SetActive(true);
        yield return new WaitUntil(() => i == 35);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "which I prepared<br>for yours.");
        yield return new WaitUntil(() => i == 36);
        Dialogue.Instance.ShowDialogue
        (gMe.transform.position + Vector3.up,
        "Eye of truth,<br>She really<br>killed her?");
        yield return new WaitUntil(() => i == 37);
        Dialogue.Instance.ShowDialogue
        (gEyeTruth.transform.position + Vector3.up,
        "...");
        yield return new WaitUntil(() => i == 38);
        //암전
        yield return new WaitForSeconds(2);

        yield return new WaitUntil(() => i == 40);
        Dialogue.Instance.ShowDialogue
        (gWitch.transform.position + Vector3.up,
        "Defendants.<br>get ready for<br>the last judgement.");
        yield return new WaitUntil(() => i == 41);
        Dialogue.Instance.ShowDialogue
        (gLaon.transform.position + Vector3.up,
        "I will.");
        yield return new WaitUntil(() => i == 42);
        //암전
        SceneManager.LoadScene("Rtm_UI");
    }
    [SerializeField] GameObject gEyeTruth;
}
