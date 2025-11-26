using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
public class Torii_Start : MonoBehaviour
{
    InArea inArea;
    GameObject circle;
    void Start()
    {
        circle = transform.GetChild(0).gameObject;
        inArea = GetComponent<InArea>();
    }
    public List<Selector_Object> selector_s = new List<Selector_Object>();
    void Update()
    {
        circle.SetActive(inArea.inArea);
        if (inArea.inArea && Input.GetKeyDown(KeyCode.S))
        {
            if (MyData.Instance.sceneNumber > -1)
            {
                Dialogue.Instance.ShowDialogueWithSelector
                (transform.position,
                "You gonna initialize<br>save data.", selector_s);
            }
            else
            {
                NewGame();
            }
        }
    }
    public void NewGame()
    {
        Save_Reset.DoReset();
        SceneManager.LoadScene("Seq1");
    }

    public void End()
    {
        Dialogue.Instance.HideDialogue();
    }
}
