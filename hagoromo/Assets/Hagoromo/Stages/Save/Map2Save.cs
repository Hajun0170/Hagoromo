using UnityEngine;


[CreateAssetMenu(fileName = "Map2Save", menuName = "Map2Save", order = 2)]
public class Map2Save : ScriptableObject
{
    private static Map2Save instance;
    public static Map2Save Instance
    {
        get
        {
            if (instance == null)
            {
                var load = Map2Save_Saver.Load();
                if (!load.isDummy)
                {
                    instance = load;
                }
                else instance = Resources.Load<Map2Save>("Map2Save");
            }
            return instance;
        }
    }
    public bool Clear = false;
    public bool isDummy = true;
    //만족시 true
    //Room 1
    public bool fstEntre;
    public bool feather1;
    public bool god1;
    //Room 2
    public bool piano;

    public int base_scrd = 0;
    public int piano_feather_count = 0;//가장 많이 받아간 갯수
    public int piano_feather_max = 4;//최대로 받을수있는 갯수

    //Room 3

    public bool god2;

    //Room5
    public bool god3;
    public bool feather2;
    public bool push;

    //Room6

    public bool feather3;

    //Room7

    public bool god4;

    //Room8

    public bool feather4;
    //Room 9

    public bool sahae;
    public bool hiddenRoom;
}
