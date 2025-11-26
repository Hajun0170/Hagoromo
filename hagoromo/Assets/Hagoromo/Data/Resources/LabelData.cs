using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LabelData", menuName = "LabelData", order = 0)]
public class LabelData : ScriptableObject
{
    private static LabelData instance;
    public static LabelData Instance
    {
        get
        {
            if (instance == null) instance = Resources.Load<LabelData>("LabelData");
            return instance;
        }
    }
    public List<Label> labels = new List<Label>();

    public Label GetValue(string key)
    {
        Label value = null;
        foreach (var item in labels)
        {
            if (item.Key == key)
            {
                value = item;
                break;
            }
        }
        return value;
    }
}

[System.Serializable]
public class Label
{
    public string Key;

    public string Name;
    public Sprite sprite;
    public GameObject gobject;
}
