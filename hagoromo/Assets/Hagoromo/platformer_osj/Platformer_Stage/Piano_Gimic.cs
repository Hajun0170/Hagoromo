using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Piano_Gimic : MonoBehaviour
{
    [SerializeField] GameObject gMiniRtmGame;
    InArea inArea;

    public List<Selector_Object> selects = new List<Selector_Object>();
    void Start()
    {
        inArea = GetComponent<InArea>();
    }
    void Update()
    {
        if (inArea.inArea)
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                Dialogue.Instance.ShowDialogueWithSelector(transform.position, "Play Piano:"
                , selects);
            }
        }
    }

    public void DoPiano()
    {
        gMiniRtmGame.SetActive(true);
        Dialogue.Instance.HideDialogue();
    }

    public void ExitPiano()
    {
        Dialogue.Instance.HideDialogue();
    }
}
