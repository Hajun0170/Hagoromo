using System.IO;
using UnityEngine;

public class Map2Save_Saver
{
    static string path = Application.persistentDataPath;
    static string fileName = "Map2SaveFile.json";
    public static void Save()
    {
        Map2Save data = Map2Save.Instance;
        string json = JsonUtility.ToJson(data, true);

        string filePath = Path.Combine(path, fileName);
        File.WriteAllText(filePath, json);
        Debug.Log($"Successfully Saved:{filePath}");
    }

    public static Map2Save Load()
    {
        Map2Save value = ScriptableObject.CreateInstance<Map2Save>();
        string filePath = Path.Combine(path, fileName);
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            JsonUtility.FromJsonOverwrite(json,value);
            Debug.Log($"Load Complete");
        }
        else
        {
            Debug.LogWarning("Save file not found..");
        }
        return value;
    }
}
