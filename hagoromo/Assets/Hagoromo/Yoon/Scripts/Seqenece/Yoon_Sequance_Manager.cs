using UnityEngine;
using System.Collections;

public class Yoon_Sequance_Manager : MonoBehaviour
{
    public Transform pianoPosition;
    public GameObject gMe, gLaonnu;
    public Laonnu_Following laonnu_Following;
    public Player_Command player_Command;
    public Player_Animation player_Animation;
    public Player_Move player_Move;
    int i = 0;
    bool isProcessing = false;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S) && isProcessing)
        {
            i++;
        }
    }
    public void StartSequance(int sequanceNumber)
    {
        switch (sequanceNumber)
        {
            case 1:
                StartCoroutine(sequance1());
                break;
            case 2:
                StartCoroutine(sequance2());
                break;
            case 3:
                StartCoroutine(sequance3());
                break;
            case 4:
                StartCoroutine(sequance4());
                break;
            case 5:
                StartCoroutine(sequance5());
                break;
            case 6:
                StartCoroutine(sequance6());
                break;
            case 7:
                StartCoroutine(sequance7());
                break;
        }
    }
    void SetSequanceMode(bool isOn)
    {
        player_Animation.UpdateState(0,0);
        isProcessing = isOn;
        player_Command.enabled = !isOn;
        player_Move.enabled = !isOn;
        player_Animation.enabled = !isOn;
        laonnu_Following.enabled = !isOn;
    }
    IEnumerator sequance1()
    {
        if(Map1Save.Instance.sequances[0]) yield break; // If already completed, exit
        SetSequanceMode(true);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Is this the place.", "slaughter");
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Just do it like <br> we did earlier.", "laonnu");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.HideDialogue();
        player_Move.enabled = true;
        player_Animation.enabled = true;

        SetSequanceMode(false);
        Map1Save.Instance.sequances[0] = true; // Mark the sequance as completed
        Map1Save_Saver.Save(); // Save the state
        
        i = 0;
        yield return null;
    }
    IEnumerator sequance2()
    {
        if(Map1Save.Instance.sequances[1]) yield break; // If already completed, exit
        SetSequanceMode(true);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Piano!", "laonnu");
        yield return new WaitUntil(() => i == 1);
        laonnu_Following.enabled = false;
        gLaonnu.LeanMove(pianoPosition.position, 1f).setOnComplete(() => { });
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "What are you doing?", "slaughter");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Did you forget <br>who I am?", "laonnu");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "I’m the Goddess <br>of Music.", "laonnu");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "As long as <br>there’s an instrument,<br> I can bestow a blessing.", "laonnu");
        yield return new WaitUntil(() => i == 5);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Really?", "slaughter");
        yield return new WaitUntil(() => i == 6);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "But you have to <br>play with me.", "laonnu");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Me?", "slaughter");
        yield return new WaitUntil(() => i == 8);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Yeah!", "laonnu");
        yield return new WaitUntil(() => i == 9);
        Dialogue.Instance.HideDialogue();
        SetSequanceMode(false);
        Map1Save.Instance.sequances[1] = true; // Mark the sequance as completed
        Map1Save_Saver.Save(); // Save the state
        i = 0;
        yield return null;
    }
    IEnumerator sequance3()
    {
        if(Map1Save.Instance.sequances[2]) yield break; // If already completed, exit
        SetSequanceMode(true);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Is this… a feather?", "slaughter");
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Feathers are the material <br>for the feathered robe.", "laonnu");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Source of my power.", "laonnu");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.HideDialogue();
        
        SetSequanceMode(false);
        Map1Save.Instance.sequances[2] = true; // Mark the sequance as completed
        Map1Save_Saver.Save(); // Save the state
        i = 0;
        yield return null;
    }
    IEnumerator sequance4()
    {
        if(Map1Save.Instance.sequances[3]) yield break; // If already completed, exit
        SetSequanceMode(true);

        yield return new WaitForSeconds(1.0f);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Power… <br>it’s surging!", "laonnu");
        yield return new WaitUntil(() => i == 1);
        // 빛나는 연출
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Huh?", "slaughter");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Look around.", "laonnu");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "You might be able <br>to see places <br>that were hidden.", "laonnu");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.HideDialogue();
        
        SetSequanceMode(false);
        Map1Save.Instance.sequances[3] = true; // Mark the sequance as completed
        Map1Save_Saver.Save(); // Save the state
        i = 0;
        yield return null;
    }
    IEnumerator sequance5()
    {
        if(Map1Save.Instance.sequances[4]) yield break; // If already completed, exit
        SetSequanceMode(true);

        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "A dash ought to <br>smash through this.", "slaughter");
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.HideDialogue();
        
        SetSequanceMode(false);
        Map1Save.Instance.sequances[4] = true; // Mark the sequance as completed
        Map1Save_Saver.Save(); // Save the state
        i = 0;
        yield return null;
    }
    IEnumerator sequance6()
    {
        if(Map1Save.Instance.sequances[5]) yield break; // If already completed, exit
        SetSequanceMode(true);

        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "I can’t get close <br>enough to attack…", "laonnu");
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.HideDialogue();
        
        SetSequanceMode(false);
        Map1Save.Instance.sequances[5] = true; // Mark the sequance as completed
        Map1Save_Saver.Save(); // Save the state
        i = 0;
        yield return null;
    }
    IEnumerator sequance7()
    {
        if(Map1Save.Instance.sequances[6]) yield break; // If already completed, exit
        SetSequanceMode(true);

        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "What is this?", "slaughter");
        yield return new WaitUntil(() => i == 1);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "This is Kamigoroshi.", "laonnu");
        yield return new WaitUntil(() => i == 2);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "A God-Killer.", "laonnu");
        yield return new WaitUntil(() => i == 3);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Why is that here?", "slaughter");
        yield return new WaitUntil(() => i == 4);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "I never explained,<br> did I?", "laonnu");
        yield return new WaitUntil(() => i == 5);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "The Temple of Suffering grants<br> people what they want right now,<br> in exchange for a soul.", "laonnu");
        yield return new WaitUntil(() => i == 6);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "In my case, since <br>I’m preparing for the trial, <br>it provides items that can <br>serve as evidence.", "laonnu");
        yield return new WaitUntil(() => i == 7);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "Huh.", "slaughter");
        yield return new WaitUntil(() => i == 8);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Anyway, <br>this Kamigoroshi…", "laonnu");
        yield return new WaitUntil(() => i == 9);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "It’s meant for <br>SUICIDE.", "laonnu");
        yield return new WaitUntil(() => i == 10);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "What do you mean?", "slaughter");
        yield return new WaitUntil(() => i == 11);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "It can’t be used for <br> anything except killing yourself.", "laonnu");
        yield return new WaitUntil(() => i == 12);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Which means…", "laonnu");
        yield return new WaitUntil(() => i == 13);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "The goddess of joy <br> killed herself?", "slaughter");
        yield return new WaitUntil(() => i == 14);
        Dialogue.Instance.ShowDialogueWithFace(gMe.transform.position + Vector3.up, "But why?", "slaughter");
        yield return new WaitUntil(() => i == 15);
        Dialogue.Instance.ShowDialogueWithFace(gLaonnu.transform.position + Vector3.up, "Yeah… who knows.", "laonnu");
        yield return new WaitUntil(() => i == 16);
        Dialogue.Instance.HideDialogue();
        
        SetSequanceMode(false);
        Map1Save.Instance.sequances[6] = true; // Mark the sequance as completed
        Map1Save_Saver.Save(); // Save the state
        i = 0;
        yield return null;
    }
}
