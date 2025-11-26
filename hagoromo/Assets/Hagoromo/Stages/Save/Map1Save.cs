using UnityEngine;

[CreateAssetMenu(fileName = "Map1Save", menuName = "Map1Save", order = 2)]
public class Map1Save : ScriptableObject
{
    private static Map1Save instance;
    public static Map1Save Instance
    {
        get
        {
            if (instance == null)
            {
                var load = Map1Save_Saver.Load();
                if (!load.isDummy)
                {
                    instance = load;
                }
                else instance = Resources.Load<Map1Save>("Map1Save");
            }
            return instance;
        }
    }
    public bool Clear = false;
    public bool isDummy = true;
    public int piano_feather_count = 0; // 가장 많이 받아간 갯수
    public int piano_feather_max = 4;//최대로 받을수있는 갯수
    public bool frog;
    public bool rtmBridge;
    public bool piano;
    public bool rangeMob;
    public bool weakBlock;
    // evidence
    public bool evidence;
    //statue
    public bool[] statue = new bool[3];
    public bool[] sequances = new bool[7];
}
