using System.IO;
using UnityEngine;

public static class Map3SaveSaver
{
    static string PathFile => Path.Combine(Application.persistentDataPath, "map3save.json");

    public static void Save()
    {
        var so = Map3Save.Instance;
        if (so == null) { Debug.LogWarning("[Map3Save] Instance null"); return; }

        // 저장 전에 더미 해제 및 안전 클램프
        so.isDummy = false;
        so.feather = Mathf.Clamp(so.feather, 0, 4);

        var json = JsonUtility.ToJson(so);
        File.WriteAllText(PathFile, json);
#if UNITY_EDITOR
        Debug.Log($"[Map3Save] Saved: {PathFile}\n{json}");
#endif
    }

    public static Map3Save Load()
    {
        var tmp = ScriptableObject.CreateInstance<Map3Save>();
        tmp.isDummy = true;

        if (File.Exists(PathFile))
        {
            var json = File.ReadAllText(PathFile);
            JsonUtility.FromJsonOverwrite(json, tmp);
            tmp.isDummy = false;
            tmp.feather = Mathf.Clamp(tmp.feather, 0, 4);
#if UNITY_EDITOR
            Debug.Log($"[Map3Save] Loaded: {PathFile}\n{json}");
#endif
        }
        return tmp;
    }

    public static void Delete()
    {
        if (File.Exists(PathFile)) File.Delete(PathFile);
#if UNITY_EDITOR
        Debug.Log($"[Map3Save] Deleted {PathFile}");
#endif
    }
}
