using UnityEngine;
using System.IO;

public class Map1Save_Saver
{
    static string path = Application.persistentDataPath;
    static string fileName = "Map1SaveFile.json";
    public static void Save()
    {
        Map1Save data = Map1Save.Instance;
        string json = JsonUtility.ToJson(data, true);

        string filePath = Path.Combine(path, fileName);
        File.WriteAllText(filePath, json);
        Debug.Log($"Successfully Saved:{filePath}");
    }

    public static Map1Save Load()
    {
        Map1Save value = ScriptableObject.CreateInstance<Map1Save>();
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
