using UnityEngine;
using System.IO;
public class Save_Reset 
{
    static string[] fileNames = new string[4]{
        "MyDataFile.json",
        "Map1SaveFile.json",
        "Map2SaveFile.json",
        "Map3SaveFile.json"
    };
    public static void DoReset()
    {
        for (int i = 0; i < 4; i++)
        {
            string filePath = Path.Combine(Application.persistentDataPath, fileNames[i]);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log($"파일 삭제됨: {filePath}");
            }
        }
        MyData.Instance.hp = 10;
    }
}
