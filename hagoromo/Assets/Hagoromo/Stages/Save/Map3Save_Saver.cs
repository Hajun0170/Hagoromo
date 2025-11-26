using UnityEngine;
using System.IO;

public class Map3Save_Saver
{
    static string path = Application.persistentDataPath;
    static string fileName = "Map3SaveFile.json";
    public static void Save()
    {
        Map3Save data = Map3Save.Instance;
        string json = JsonUtility.ToJson(data, true);

        string filePath = Path.Combine(path, fileName);
        File.WriteAllText(filePath, json);
        Debug.Log($"Successfully Saved:{filePath}");
    }

    public static Map3Save Load()
    {
        Map3Save value = ScriptableObject.CreateInstance<Map3Save>();
        string filePath = Path.Combine(path, fileName);
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            JsonUtility.FromJsonOverwrite(json, value);
            Debug.Log($"Load Complete");
        }
        else
        {
            Debug.LogWarning("Save file not found..");
        }
        return value;
    }
}
