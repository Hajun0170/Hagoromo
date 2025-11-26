using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace scene2
{
    public class StoryManager : MonoBehaviour
    {
        [SerializeField] Transform tLaonnu, tMe;
        public void InPiano()
        {
            if (!Map2Save.Instance.piano)
                StartCoroutine(inPiano());
        }

        void Halt()
        {
            tMe.GetComponent<Player_Command>().enabled = false;
            tMe.GetComponent<Player_Move>().enabled = false;
            tMe.GetComponent<Player_Animation>().UpdateState(0, 0);

            tLaonnu.GetComponent<Laonnu_Fly>().enabled = false;
            LeanTween.cancel(tLaonnu.gameObject);
            tLaonnu.GetComponent<Laonnu_Following>().enabled = false;
        }

        void Resume()
        {
            Dialogue.Instance.HideDialogue();
            tMe.GetComponent<Player_Command>().enabled = true;
            tMe.GetComponent<Player_Move>().enabled = true;

            tLaonnu.GetComponent<Laonnu_Fly>().enabled = true;
            tLaonnu.GetComponent<Laonnu_Following>().enabled = true;
        }
        int index = 0;
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.S)) index++;
        }

        void Start()
        {
            if (!Map2Save.Instance.fstEntre)
            {
                StartCoroutine(fstEntre());
            }
        }
        IEnumerator fstEntre()
        {
            yield return null;
            index = 0;
            Halt();
            Dialogue.Instance.ShowDialogueWithFace
            (tMe.position + Vector3.up, "Where we should go?<br>It have forks.", "slaughter");
            yield return new WaitUntil(() => index >= 1);
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "I have no idea,<br>But We can't go<br>to the left", "laonnu");
            yield return new WaitUntil(() => index >= 2);
            Resume();
            Map2Save.Instance.fstEntre = true;
        }
        IEnumerator inPiano()
        {
            yield return null;
            index = 0;
            Halt();
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "Oh!<br>That's the piano!", "laonnu");
            yield return new WaitUntil(() => index >= 1);
            Dialogue.Instance.ShowDialogueWithFace
            (tMe.position + Vector3.up, "It's nearer<br>than before.", "slaughter");
            yield return new WaitUntil(() => index >= 2);
            Map2Save.Instance.piano = true;
            Resume();
        }

        public void push()
        {
            if (!Map2Save.Instance.push)
            {
                StartCoroutine(Push());
            }
        }
        IEnumerator Push()
        {
            yield return null;
            Halt();
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "Umm..<br>Let's investigate<br>in the back", "laonnu");
            yield return new WaitUntil(() => Input.GetKey(KeyCode.S));
            Resume();
            Map2Save.Instance.push = true;
        }

        public void sahae()
        {
            if (!Map2Save.Instance.sahae)
            {
                StartCoroutine(Sahae());
            }
        }
        IEnumerator Sahae()
        {
            yield return null;
            Halt();
            index = 0;
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "What's this?<br>It wasn't written by<br>High Lang.", "laonnu");
            yield return new WaitUntil(() => index >= 1);
            Dialogue.Instance.ShowDialogueWithFace
            (tMe.position + Vector3.up, "Even you can't<br>read this?", "slaughter");
            yield return new WaitUntil(() => index >= 2);
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "Yes.<br>It could be <br>a mythologic doc.<br>I guess.", "laonnu");
            yield return new WaitUntil(() => index >= 3);
            Dialogue.Instance.ShowDialogueWithFace
            (tMe.position + Vector3.up, "It will be<br>used to evidence?", "slaughter");
            yield return new WaitUntil(() => index >= 4);
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "Sure.", "laonnu");
            yield return new WaitUntil(() => index >= 5);
            Dialogue.Instance.ShowDialogueWithFace
            (tMe.position + Vector3.up, "Then,<br>It's fine.", "slaughter");
            yield return new WaitUntil(() => index >= 6);
            Resume();
            Map2Save.Instance.sahae = true;
            MyData.Instance.evidence++;
            MyData_Saver.Save();
        }

        public void HiddenRoom()
        {
            if (!Map2Save.Instance.hiddenRoom)
            {
                StartCoroutine(hiddenRoom());
            }
        }

        IEnumerator hiddenRoom()
        {
            yield return null;
            Halt();
            index = 0;
            yield return new WaitUntil(() => index >= 1);
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "Hidden Room?", "laonnu");
            yield return new WaitUntil(() => index >= 2);
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "There are<br>books!", "laonnu");
            yield return new WaitUntil(() => index >= 3);
            yield return new WaitForSeconds(1);
            Dialogue.Instance.ShowDialogue
            (tLaonnu.position + Vector3.up, "Hey.");
            yield return new WaitUntil(() => index >= 4);
            Dialogue.Instance.ShowDialogue
            (tLaonnu.position + Vector3.up, "I can<br>read this<br>now.");
            yield return new WaitUntil(() => index >= 5);
            Dialogue.Instance.ShowDialogue
            (tMe.position + Vector3.up, "Then,What's<br>the content?");
            yield return new WaitUntil(() => index >= 6);
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "When a goddess<br>fall from<br>SAKURA tree,", "laonnu");
            yield return new WaitUntil(() => index >= 7);
            Dialogue.Instance.ShowDialogueWithFace
            (tLaonnu.position + Vector3.up, "The end<br>begins.", "laonnu");
            yield return new WaitUntil(() => index >= 8);
            Dialogue.Instance.ShowDialogueWithFace
            (tMe.position + Vector3.up, "Is that..", "slaughter");
            yield return new WaitUntil(() => index >= 9);
            Dialogue.Instance.ShowDialogue
            (tMe.position + Vector3.up, "Same as<br>your thought.");
            yield return new WaitUntil(() => index >= 10);
            Resume();
            Map2Save.Instance.hiddenRoom = true;
        }
    }
}