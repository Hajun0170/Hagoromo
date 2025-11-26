using UnityEngine;

[CreateAssetMenu(fileName = "Map3Save", menuName = "Map3Save", order = 2)]
public class Map3Save : ScriptableObject
{
    private static Map3Save instance;
    public static Map3Save Instance
    {
        get
        {
            if (instance == null)
            {
                var load = Map3Save_Saver.Load();
                if (!load.isDummy)
                {
                    instance = load;
                }
                else instance = Resources.Load<Map3Save>("Map3Save");
            }
            return instance;
        }
    }
    public bool Clear = false;
    public bool isDummy = true;

    [Range(0,4)]
    public int feather = 0;            // 현재 깃털 수, 최대4)
    public bool evidence = false;      // 증거 1개
    public bool[] statues = new bool[3]; // 석상 3개 (활성화/사용 여부)
    public bool jumpFeatherPicked = false; // 점프맵 깃털 회수 여부
}
