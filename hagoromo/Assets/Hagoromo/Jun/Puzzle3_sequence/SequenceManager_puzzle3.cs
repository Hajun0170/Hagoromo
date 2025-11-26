using System.Collections;
using UnityEngine;

public class SequenceManager_puzzle3 : MonoBehaviour
{
    [Header("Refs")]
    public Transform tPiano;                // 필요 시 사용
    public Transform tMe, tLaonnu;

    int iIndex = 0;
    bool bProcessing = false;

    void Awake()
    {
        if (tMe == null) tMe = GameObject.Find("me")?.transform;
        if (tLaonnu == null) tLaonnu = GameObject.Find("laonnu")?.transform;
    }

    void Update()
    {
        if (bProcessing && Input.GetKeyDown(KeyCode.S))
            iIndex++;
    }

    void Halt()
    {
        var pc = tMe.GetComponent<Player_Command>(); if (pc) pc.enabled = false;
        var pm = tMe.GetComponent<Player_Move>(); if (pm) pm.enabled = false;
        var pa = tMe.GetComponent<Player_Animation>(); if (pa) pa.UpdateState(0, 0);

        var fly = tLaonnu.GetComponent<Laonnu_Fly>(); if (fly) fly.enabled = false;
        LeanTween.cancel(tLaonnu.gameObject);
        var follow = tLaonnu.GetComponent<Laonnu_Following>(); if (follow) follow.enabled = false;
    }

    void Resume()
    {
        if (Dialogue.Instance != null) Dialogue.Instance.HideDialogue();

        var pc = tMe.GetComponent<Player_Command>(); if (pc) pc.enabled = true;
        var pm = tMe.GetComponent<Player_Move>(); if (pm) pm.enabled = true;

        var fly = tLaonnu.GetComponent<Laonnu_Fly>(); if (fly) fly.enabled = true;
        var follow = tLaonnu.GetComponent<Laonnu_Following>(); if (follow) follow.enabled = true;
    }

    // 외부 호출(구역 트리거가 이걸 부름)
    public void StartSequance(int iNumber)
    {
        switch (iNumber)
        {
            case 1: StartCoroutine(Co_Seq1()); break; //스테이지 시작 구간
            case 2: StartCoroutine(Co_Seq2()); break; //여신상 앞
            case 3: StartCoroutine(Co_Seq3()); break; //어두운 가로등 구간
            case 4: StartCoroutine(Co_Seq4()); break; //하강 구간
            case 5: StartCoroutine(Co_Seq5()); break; //증거 비밀방
            case 6: StartCoroutine(Co_Seq6()); break; // 보스방 앞
            default: Debug.LogWarning($"[SequenceManager] Unknown sequance: {iNumber}"); break;

        }
        Debug.Log($"[SEQ] StartSequance({iNumber}), dlg={(Dialogue.Instance != null)}");
    }


    // ===== 시퀀스들 =====
    IEnumerator Co_Seq1()
    {
        yield return null;
        iIndex = 0; bProcessing = true; Halt();

        Vector2 vMe = (Vector2)tMe.position;
        Vector2 vLaonnu = (Vector2)tLaonnu.position;

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "Something about<br>this place feels… off.", "slaughter");
        yield return new WaitUntil(() => iIndex >= 1);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "It’s… spacious.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 2);

        Resume(); bProcessing = false; iIndex = 0;
        
        Debug.Log("[SEQ] Enter Co_FirstEnter");
    }

    IEnumerator Co_Seq2()
    {
       yield return null;
        iIndex = 0; bProcessing = true; Halt();

        Vector2 vMe = (Vector2)tMe.position;
        Vector2 vLaonnu = (Vector2)tLaonnu.position;

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "What’s this statue?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 1);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "It’s a goddess statue.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 2);

         Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "If we activate it,<br>we can open the path ahead.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 3);

        Resume(); bProcessing = false; iIndex = 0;
        
        Debug.Log("[SEQ] Enter Co_FirstEnter");
    }

    IEnumerator Co_Seq3()
    {
        yield return null;
        iIndex = 0; bProcessing = true; Halt();

        Vector2 vMe = (Vector2)tMe.position;
        Vector2 vLaonnu = (Vector2)tLaonnu.position;

         Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Hold on.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 1);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "What is it?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 2);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Don’t you think<br>it’s strangely dark around here?", "laonnu");
        yield return new WaitUntil(() => iIndex >= 3);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "You’re right.<br>Is something here?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 4);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Let’s look<br>around this area.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 5);

          Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "Yeah.<br>(Let’s hover the cursor and see.)", "slaughter");
        yield return new WaitUntil(() => iIndex >= 6);

        Resume(); bProcessing = false; iIndex = 0;
        
        Debug.Log("[SEQ] Enter Co_FirstEnter");
    }

    IEnumerator Co_Seq4()
    {
        yield return null;
        iIndex = 0; bProcessing = true; Halt();

        Vector2 vMe = (Vector2)tMe.position;
        Vector2 vLaonnu = (Vector2)tLaonnu.position;

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Once we finish<br>exploring here, that’s it.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 1);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "Hey…", "slaughter");
        yield return new WaitUntil(() => iIndex >= 2);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Hm?", "laonnu");
        yield return new WaitUntil(() => iIndex >= 3);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "Do you…<br>want to be human?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 4);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "If I had to choose,<br>I guess so.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 5);

        Dialogue.Instance.ShowDialogueWithFace(
           vLaonnu + Vector2.up * 0.5f,
           "I just<br>can’t keep being a god anymore.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 6);


        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "A world where gods die…<br>what would <br>that even be like?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 7);

         Dialogue.Instance.ShowDialogueWithFace(
           vLaonnu + Vector2.up * 0.5f,
           "Who knows.<br>I’ve never actually <br>experienced it myself.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 8);

        Resume(); bProcessing = false; iIndex = 0;

        Debug.Log("[SEQ] Enter Co_FirstEnter");
    }

    IEnumerator Co_Seq5()
    {
        
        yield return null;
        iIndex = 0; bProcessing = true; Halt();

        Vector2 vMe = (Vector2)tMe.position;
        Vector2 vLaonnu = (Vector2)tLaonnu.position;

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Ugh, gross!", "laonnu");
        yield return new WaitUntil(() => iIndex >= 1);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "This is… an eye,<br> isn’t it?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 2);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "It’s one of Crybaby’s eyes.<br>Why is this even here?", "laonnu");
        yield return new WaitUntil(() => iIndex >= 3);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "Crybaby? You mean… <br>the Goddess of Tears?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 4);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Yeah.<br>She can only see the truth.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 5);

        Dialogue.Instance.ShowDialogueWithFace(
           vLaonnu + Vector2.up * 0.5f,
           "And whenever<br>she sees someone truly wronged,", "laonnu");
        yield return new WaitUntil(() => iIndex >= 6);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "she just bursts<br>into tears.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 7);

        Dialogue.Instance.ShowDialogueWithFace(
           vLaonnu + Vector2.up * 0.5f,
           "One day,<br>she cried so much…", "laonnu");
        yield return new WaitUntil(() => iIndex >= 8);

        Dialogue.Instance.ShowDialogueWithFace(
           vLaonnu + Vector2.up * 0.5f,
           "that one of<br>her eyes fell out.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 9);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "(That’s…<br>unexpectedly gory.)", "slaughter");
        yield return new WaitUntil(() => iIndex >= 10);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "Anyway,<br>this could still serve as evidence.", "slaughter");
        yield return new WaitUntil(() => iIndex >= 11);

        Resume(); bProcessing = false; iIndex = 0;

        Debug.Log("[SEQ] Enter Co_FirstEnter");
    }
    
    IEnumerator Co_Seq6()
    {
        yield return null;
        iIndex = 0; bProcessing = true; Halt();

        Vector2 vMe = (Vector2)tMe.position;
        Vector2 vLaonnu = (Vector2)tLaonnu.position;

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Ugh, gross!", "laonnu");
        yield return new WaitUntil(() => iIndex >= 1);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "This is… an eye,<br> isn’t it?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 2);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "It’s one of Crybaby’s eyes.<br>Why is this even here?", "laonnu");
        yield return new WaitUntil(() => iIndex >= 3);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "Crybaby? You mean… <br>the Goddess of Tears?", "slaughter");
        yield return new WaitUntil(() => iIndex >= 4);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "Yeah.<br>She can only see the truth.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 5);

         Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "And whenever<br>she sees someone truly wronged,", "laonnu");
        yield return new WaitUntil(() => iIndex >= 6);

        Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "she just bursts<br>into tears.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 7);

         Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "One day,<br>she cried so much…", "laonnu");
        yield return new WaitUntil(() => iIndex >= 8);

         Dialogue.Instance.ShowDialogueWithFace(
            vLaonnu + Vector2.up * 0.5f,
            "that one of<br>her eyes fell out.", "laonnu");
        yield return new WaitUntil(() => iIndex >= 9);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "(That’s…<br>unexpectedly gory.)", "slaughter");
        yield return new WaitUntil(() => iIndex >= 10);

        Dialogue.Instance.ShowDialogueWithFace(
            vMe + Vector2.up * 0.5f,
            "Anyway,<br>this could still serve as evidence.", "slaughter");
        yield return new WaitUntil(() => iIndex >= 11);

        Resume(); bProcessing = false; iIndex = 0;
        
        Debug.Log("[SEQ] Enter Co_FirstEnter");
    }
}
