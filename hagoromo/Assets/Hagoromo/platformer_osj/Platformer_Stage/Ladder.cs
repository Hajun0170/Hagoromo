using System.Collections;
using UnityEngine;

public class Ladder : MonoBehaviour
{
    InArea inArea;
    Transform tPlayer;
    void Start()
    {
        tPlayer = GameObject.FindWithTag("Player").transform;
        inArea = GetComponent<InArea>();
    }

    int index = 0;
    void UpIndex() => index++;

    IEnumerator UpLadder(int cnt)
    {
        while (true)
        {
            yield return null;
            for (int i = 0; i < cnt; i++)
            {
                //RtmPattern 만들기
                yield return new WaitUntil(() => index > i);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        //사다리 길이,플레이어 y위치 고려
        if (inArea.inArea && Input.GetKeyDown(KeyCode.W))
        {
            //몇번 하는가
            int cur = (int)(transform.position.y + transform.localScale.y / 2 - transform.position.y) / 3;
            //플레이어 위치 초기화
            float new_y = transform.position.y + transform.localScale.y / 2 - ((int)(transform.position.y + transform.localScale.y / 2 - transform.position.y) / 3) * 3;
            transform.position = new Vector2(transform.position.x, new_y);
        }
    }
}
