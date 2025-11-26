using UnityEngine;

public class AutoSaver : MonoBehaviour
{
    void Update()
    {
        time += Time.deltaTime;
        if (time >= time_limit)
        {
            time = 0;
            MyData_Saver.Save();
            Map1Save_Saver.Save();
            Map2Save_Saver.Save();
            Map3Save_Saver.Save();
        }
    }
    float time_limit = 10;
    float time = 0;
}
