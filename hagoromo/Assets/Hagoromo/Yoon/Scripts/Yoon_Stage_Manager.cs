using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Yoon_Stage_Manager : MonoBehaviour
{
    public List<GameObject> obstacles;
    public GameObject rtmBridgeEnd;
    public List<GameObject> helpfulObjects;
    public List<GameObject> sequances;
    public UnityEvent evidence;
    void Start()
    {
        // Initialize obstacles or any other setup if needed
        CheckObstacles();
        CheckHelpfulObjects();
        LeanTween.cancelAll();
    }
    public void Save()
    {
        Map1Save_Saver.Save();
    }
    void CheckObstacles()
    {
        for (int i = 0; i < obstacles.Count; i++)
        {
            switch (obstacles[i].name)
            {
                case "Monster Encounter":
                    if (Map1Save.Instance.frog)
                    {
                        obstacles[i].SetActive(false);
                    }
                    break;
                case "Piano Gimmik":
                    if (Map1Save.Instance.piano)
                    {
                        obstacles[i].SetActive(false);
                    }
                    break;
                case "Rtm Bridge":
                    if (Map1Save.Instance.rtmBridge)
                    {
                        obstacles[i].SetActive(false);
                        rtmBridgeEnd.SetActive(true);
                    }
                    break;
                case "Monster_Range":
                    if (Map1Save.Instance.rangeMob)
                    {
                        obstacles[i].SetActive(false);
                    }
                    break;
                case "Weak Blocks":
                    if (Map1Save.Instance.weakBlock)
                    {
                        obstacles[i].SetActive(false);
                    }
                    break;
                default:
                    break;
            }
        }
    }
    void CheckHelpfulObjects()
    {
        for (int i = 0; i < helpfulObjects.Count; i++)
        {
            switch (helpfulObjects[i].name)
            {
                case "statue":
                    if (Map1Save.Instance.statue[0])
                    {
                        helpfulObjects[i].SetActive(false);
                    }
                    break;
                case "statue (1)":
                    if (Map1Save.Instance.statue[1])
                    {
                        helpfulObjects[i].SetActive(false);
                    }
                    break;
                case "statue (2)":
                    if (Map1Save.Instance.statue[2])
                    {
                        helpfulObjects[i].SetActive(false);
                    }
                    break;
                default:
                    break;
            }
        }
        if (Map1Save.Instance.evidence)
        {
            evidence.Invoke();
        }
    }
    public void UseStaute(int index)
    {
        Map1Save.Instance.statue[index] = true;
    }
    public void SaveResults(string result)
    {
        switch (result)
        {
            case "piano":
                Map1Save.Instance.piano = true;
                break;
            case "frog":
                Map1Save.Instance.frog = true;
                break;
            case "rtmBridge":
                Map1Save.Instance.rtmBridge = true;
                break;
            case "rangeMob":
                Map1Save.Instance.rangeMob = true;
                break;
            case "weakBlock":
                Map1Save.Instance.weakBlock = true;
                break;
            default:
                Debug.LogWarning("Unknown result type: " + result);
                break;
        }
    }
}
