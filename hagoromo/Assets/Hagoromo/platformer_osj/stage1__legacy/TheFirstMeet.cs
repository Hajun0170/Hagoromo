using System.Collections;
using UnityEngine;

public class TheFirstMeet : MonoBehaviour
{
    int i = 0;
    void Start() => StartCoroutine(Coroutine());
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) i++;
    }

    [SerializeField] Transform t1, t2;
    IEnumerator Coroutine()
    {
        while (true)
        {
            yield return null;
            if (i >= 3)
            {
                this.enabled = false;
                break;
            }
            //?
            Dialogue.Instance.ShowDialogue(t1.position,"?");
            yield return new WaitUntil(() => i >= 1);
            //!
            Dialogue.Instance.ShowDialogue(t2.position,"!");
            yield return new WaitUntil(() => i >= 2);
            //..
            Dialogue.Instance.ShowDialogue(t1.position,"...");
            yield return new WaitUntil(() => i >= 3);
            Dialogue.Instance.HideDialogue();
            GetComponent<Stage>().EndFirstMeet();
        }
    }
}
