using System.Collections;
using UnityEngine;

public class Cthulu : MonoBehaviour
{
    int i = 0;
    void Start() => StartCoroutine(Coroutine());//눈 받을지 안받을지 선택
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) i++;
    }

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
            print("?");
            yield return new WaitUntil(() => i >= 1);
            //!
            print("!");
            yield return new WaitUntil(() => i >= 2);
            //..
            print("...");
            yield return new WaitUntil(() => i >= 3);
            //end
        }
    }
}
