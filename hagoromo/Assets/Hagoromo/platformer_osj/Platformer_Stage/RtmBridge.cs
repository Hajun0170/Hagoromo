using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RtmBridge : MonoBehaviour
{
    [SerializeField] Transform[] tBridges = new Transform[3];
    [SerializeField] List<Vector2> tBridgesOriginalTransform = new List<Vector2>(3);
    [SerializeField] Transform[] tBridgesDestination = new Transform[3];
    [SerializeField] InArea inArea;
    public float[] Times;
    //1,3,5 /2
    public GameObject explainPrefab;
    Transform player;         // 플레이어 Transform
    GameObject currentExplain;
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        for (int i = 0; i < 3; i++)
        {
            tBridgesOriginalTransform.Add(new Vector2(tBridges[i].position.x, tBridges[i].position.y));
        }
    }
    public void Init()
    {
        Debug.Log("Init");
        LeanTween.cancel(tBridges[index].gameObject);
        index = -1;
        StopAllCoroutines();

        for (int i = 0; i < 3; i++)
        {
            tBridges[i].position = new Vector2(tBridgesOriginalTransform[i].x, tBridgesOriginalTransform[i].y);
        }
    }
    int index = -1;
    bool isEnd = false;
    public bool isIn = false;
    IEnumerator Game()
    {
        ShowExplain();
        index = 0;
        while (!isEnd)
        {
            yield return null;
            tBridges[0].LeanMoveY(tBridgesDestination[0].position.y, Times[0]);
            yield return new WaitUntil(() => index > 0);
            LeanTween.cancel(tBridges[0].gameObject);
            tBridges[1].LeanMoveY(tBridgesDestination[1].position.y, Times[1]);
            yield return new WaitUntil(() => index > 1);
            LeanTween.cancel(tBridges[1].gameObject);
            tBridges[2].LeanMoveY(tBridgesDestination[2].position.y, Times[2]);
            yield return new WaitUntil(() => index > 2);
            LeanTween.cancel(tBridges[2].gameObject);

            for (int i = 0; i < 3; i++)
            {
                tBridges[i].GetComponent<BoxCollider2D>().isTrigger = false;
            }
            isEnd = true;
        }
        HideExplain();
    }
    void Update()
    {
        if (index == -1)
        {
            //영역내, 아무키나 누를시->Game()
            if (inArea.inArea && Input.anyKey)
            {
                StopAllCoroutines();
                StartCoroutine(Game());
            }
        }
        else if (index == 0)
        {
            bool buttonClick = Input.GetKeyDown(KeyCode.S);
            if (buttonClick)
            {
                if (isIn)
                {
                    Debug.Log("success");
                    index = 1;
                    isIn = false;
                }
                else
                {
                    Init();
                }
            }
        }
        else if (index == 1)
        {
            bool buttonClick = Input.GetKeyDown(KeyCode.S);
            if (buttonClick)
            {
                if (isIn)
                {
                    Debug.Log("success");
                    index = 2;
                    isIn = false;
                }
                else
                {
                    Init();
                }
            }
        }
        else if (index == 2)
        {
            bool buttonClick = Input.GetKeyDown(KeyCode.S);
            if (buttonClick)
            {
                if (isIn)
                {
                    Debug.Log("success");
                    index = 3;
                    isIn = false;
                }
                else
                {
                    Init();
                }
            }
        }
    }
    public void In()
    {
        isIn = true;
    }
    void ShowExplain()
    {
        if (currentExplain == null)
        {
            currentExplain = Instantiate(explainPrefab, player);
            currentExplain.transform.localPosition = new Vector3(0, 1.5f, 0); // 플레이어 머리 위
        }
    }

    void HideExplain()
    {
        if (currentExplain != null)
        {
            Destroy(currentExplain);
            currentExplain = null;
        }
    }
}
