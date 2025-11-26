using System.IO;
using UnityEngine;

public class MyData_Saver
{
    static string path = Application.persistentDataPath;
    static string fileName = "MyDataFile.json";
    public static void Save()
    {
        MyData data = MyData.Instance;
        string json = JsonUtility.ToJson(data, true);

        string filePath = Path.Combine(path, fileName);
        File.WriteAllText(filePath, json);
        Debug.Log($"Successfully Saved:{filePath}");
    }

    public static MyData Load()
    {
        MyData value = ScriptableObject.CreateInstance<MyData>();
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
