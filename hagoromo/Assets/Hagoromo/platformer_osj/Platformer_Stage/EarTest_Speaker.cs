using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class EarTest_Speaker : MonoBehaviour
{
    public void Play(EventReference event_)
    {
        EventInstance instance = RuntimeManager.CreateInstance(event_);
        instance.start();
    }

    public void Judge(int i)
    {
        manager.ToNext(i);
        Dialogue.Instance.HideDialogue();
    }

    public List<Selector_Object> selects = new List<Selector_Object>();
    public void ShowJudge()
    {
        Dialogue.Instance.ShowDialogueWithSelector(transform.position, "The RightSound is..", selects);
    }

    EarTest_Manager manager;
    InArea inArea;
    void Start()
    {
        manager = FindFirstObjectByType<EarTest_Manager>();
        inArea = GetComponent<InArea>();
    }

    void Update()
    {
        if (inArea.inArea && Input.GetKeyDown(KeyCode.S))
        {
            ShowJudge();   
        }
    }
}
