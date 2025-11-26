using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public class EarTest_Manager : MonoBehaviour
{
    //P/F 여부 상관없이 끝나면 문 열어줌
    public List<EarTest_Source> sources = new List<EarTest_Source>(3);
    public void StartEarTest()
    {
        if (!Map2Save.Instance.feather3)
            StartCoroutine(EarTest());
        else
            esc.enabled = true;
    }

    public EarTest_Speaker speaker;
    public EarTest_Red red;
    public EarTest_Blue blue;

    int index = -1;

    bool[] result = new bool[3];

    int[] answer = new int[3]{
        0,1,0
    };

    public void ToNext(int i)
    {
        bool flag = answer[index] == i;
        result[index] = flag;
        index++;
    }

    void Init()
    {
        speaker.Play(sources[index].speaker);
        red.Init(sources[index].red);
        blue.Init(sources[index].blue);
    }
    IEnumerator EarTest()
    {
        yield return null;
        index = 0;
        //0번째 시작
        Init();

        yield return new WaitUntil(() => index >= 1);
        //1번째 시작

        Init();
        yield return new WaitUntil(() => index >= 2);
        //2번째 시작

        Init();

        yield return new WaitUntil(() => index >= 3);
        //끝
        speaker.enabled = false;
        red.enabled = false;
        blue.enabled = false;
        //보상 줄지 말지 결정
        if (result[0] && result[1] && result[2])
        {
            gFeath.SetActive(true);
            Map2Save.Instance.feather3 = true;
        }
        //엘베 띄우기
        esc.enabled = true;
    }
    void Start()
    {
        esc.enabled = false;
    }
    [SerializeField] Escalator esc;
    [SerializeField] GameObject gFeath;
}

[System.Serializable]
public class EarTest_Source
{
    public EventReference speaker, red, blue;
}