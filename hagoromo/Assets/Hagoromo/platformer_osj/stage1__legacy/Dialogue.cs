using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dialogue : MonoBehaviour
{
    private static Dialogue instance;
    public static Dialogue Instance
    {
        get
        {
            if (instance == null) instance = FindFirstObjectByType<Dialogue>();
            return instance;
        }
    }

    void Sizer(string text)
    {
        string[] t_blocks = text.Split("<br>");
        int len = t_blocks[0].Length;
        for (int i = 0; i < t_blocks.Length; i++)
        {
            if (t_blocks[i].Length > len) len = t_blocks[i].Length;
        }
        transform.GetChild(0).GetComponent<SpriteRenderer>().size =
        new Vector3(len * 0.25f + 0.5f, t_blocks.Length);

        transform.GetChild(1).Translate(Vector2.up * (t_blocks.Length - 1) * 0.25f);
        transform.GetChild(0).Translate(Vector2.up*(t_blocks.Length-1)*0.25f);
    }

    public void ShowDialogue(Vector2 pos, string text)
    {
        
        transform.GetChild(3).gameObject.SetActive(false);
        transform.GetChild(4).gameObject.SetActive(true);
        transform.GetChild(0).gameObject.SetActive(true);
        transform.GetChild(1).gameObject.SetActive(true);


        transform.GetChild(0).position = pos + Vector2.up * 0.5f;
        transform.GetChild(1).position = pos + Vector2.up * 0.9f;
        transform.GetChild(4).position = pos;
        Sizer(text);
        transform.GetChild(1).GetComponent<TMPro.TextMeshPro>().text = text;
    }

    public void ShowDialogueWithFace(Vector2 pos, string text, string name)
    {
        //LabelData로 이미지 불러옴
        transform.GetChild(0).gameObject.SetActive(true);
        transform.GetChild(1).gameObject.SetActive(true);
        transform.GetChild(3).gameObject.SetActive(true);
        transform.GetChild(4).gameObject.SetActive(true);

        transform.GetChild(0).position = pos + Vector2.up * 0.5f;
        transform.GetChild(1).position = pos + Vector2.up * 0.9f;
        Sizer(text);

        transform.GetChild(4).position = pos;
        transform.GetChild(1).GetComponent<TMPro.TextMeshPro>().text = text;

        float x_pos = -((transform.GetChild(0).GetComponent<SpriteRenderer>().size.x+1.3f) / 2.0f);
        transform.GetChild(3).position = new Vector2(pos.x + x_pos, transform.GetChild(0).position.y);
        transform.GetChild(3).GetChild(2).GetComponent<TMPro.TMP_Text>().text = name;
        transform.GetChild(3).GetChild(0).GetComponent<SpriteRenderer>().sprite = LabelData.Instance.GetValue(name).sprite;
    }
    IEnumerator UpdateFace()
    {
        yield return new WaitUntil(() => transform.GetChild(3).gameObject.activeSelf);
        transform.GetChild(3).GetChild(2).GetComponent<TMPro.TMP_Text>().text = name;
        transform.GetChild(3).GetChild(0).GetComponent<SpriteRenderer>().sprite = LabelData.Instance.GetValue(name).sprite;
    }
    [SerializeField] GameObject pSelector;
    public void ShowDialogueWithSelector(Vector2 pos, string text, List<Selector_Object> selectors)
    {
        foreach (Transform child in transform.GetChild(2))
        {
            Destroy(child.gameObject);
        }   

        transform.GetChild(4).gameObject.SetActive(true);
        transform.GetChild(3).gameObject.SetActive(false);
        transform.GetChild(0).gameObject.SetActive(true);
        transform.GetChild(1).gameObject.SetActive(true);
        transform.GetChild(2).gameObject.SetActive(true);

        transform.GetChild(0).position = pos + Vector2.up * 0.5f;
        transform.GetChild(1).position = pos + Vector2.up*0.9f;
        
        transform.GetChild(2).position = pos + Vector2.up*2;
        Sizer(text);
        
        transform.GetChild(4).position = pos;
        transform.GetChild(1).GetComponent<TMPro.TextMeshPro>().text = text;

        //선택지창 만들기

        for (int i = 0; i < selectors.Count; i++)
        {
            var item = selectors[i];

            var obj = Instantiate(pSelector);
            obj.transform.SetParent(transform.GetChild(2));

            obj.transform.localPosition = new Vector2(3*(i-(selectors.Count-1)/2.0f), 0);

            if (obj.TryGetComponent(out Dialogue_Selector ds))
            {
                ds.Init(item);
            }
        }
    }
    public void HideDialogue()
    {
        transform.GetChild(0).gameObject.SetActive(false);
        transform.GetChild(1).gameObject.SetActive(false);
        transform.GetChild(2).gameObject.SetActive(false);

        transform.GetChild(3).gameObject.SetActive(false);

        transform.GetChild(4).gameObject.SetActive(false);

        foreach (Transform child in transform.GetChild(2))
        {
            Destroy(child.gameObject);
        }
    }
}
