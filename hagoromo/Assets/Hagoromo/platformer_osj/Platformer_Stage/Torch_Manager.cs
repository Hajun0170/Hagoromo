using System.Collections.Generic;
using UnityEngine;

public class Torch_Manager : MonoBehaviour
{
    bool did_get = false;
    public GameObject pGodess;
    public List<bool> torches = new List<bool>(4) { true, true, true, true };
    public void Torch_Update(int i, bool trigger)
    {
        torches[i] = trigger;
        bool flag = (torches[0] == true && torches[1] == false
        && torches[2] == false && torches[3] == true);
        if (flag && !did_get)
        {
            //game clear
            var obj = Instantiate(pGodess);
            obj.transform.position = transform.position;
            did_get = true;
        }
    }   
}
