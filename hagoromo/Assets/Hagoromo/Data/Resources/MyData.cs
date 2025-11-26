using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MyData", menuName = "MyData", order = 1)]
public class MyData : ScriptableObject
{
    private static MyData instance;
    public static MyData Instance
    {
        get
        {
            if (instance == null)
            {
                var load = MyData_Saver.Load();
                if (!load.isDummy)
                {
                    instance = load;
                }
                else instance = Resources.Load<MyData>("MyData");
            }
            return instance;
        }
    }
    public bool isDummy = true;
    public int feather = 0;

    public int feather_osj_room = 0;
    public int feather_ysh_room = 0;

    public int feather_pjh_room = 0;
    public int goddess = 4;

    public int evidence = 0;

    public int hp = 10;

    //그 외 데이터

    public int sceneNumber = -1;//최근에 들어간 씬

    public bool startFeather = false;//이스터에그 먹기


    //재판 데이터
    public int mode = 0;//0->easy 1-> hard 2->expert
    public float score;
    public float precision;
    public int combo = 0;

    public int max_feather;
    public int myGet_Feather;

    //재도전(부활)
    public int redo_coin = 3;
}
