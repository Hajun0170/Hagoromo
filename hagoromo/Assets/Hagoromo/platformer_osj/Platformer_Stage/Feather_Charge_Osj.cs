using System.Collections.Generic;
using UnityEngine;

public class Feather_Charge_Osj : MonoBehaviour
{
    InArea inArea;
    public List<ChargeEvent> c_events = new List<ChargeEvent>();
    void Start()
    {
        inArea = GetComponent<InArea>();

        rate = MyData.Instance.feather_osj_room / (float)max;
        trRate.LeanMoveLocalY(-1 + rate, 0.2f);
        tRate.text = $"{(int)(rate * 100)}%";
        DoEvent();
    }
    float rate;
    void DoEvent()
    {
        foreach (var item in c_events)
        {
            if (item.rate <= rate)
            {
                SendMessage(item.eMessage);
            }
        }
    }
    void Clear()
    {
        Map2Save.Instance.Clear = true;
        Map2Save_Saver.Save();
    }
    [SerializeField] GameObject gHiddenBridge;
    void Space1()
    {
        gHiddenBridge.SetActive(true);
    }
    [SerializeField] GameObject gDoor,gLight;
    void Space2()
    {
        gLight.SetActive(true);
        gDoor.SetActive(false);
    }
    int max = 8;

    [SerializeField] TMPro.TMP_Text tRate;
    [SerializeField] Transform trRate;
    void Update()
    {
        if (inArea.inArea && Input.GetKeyDown(KeyCode.S))
        {
            MyData.Instance.feather_osj_room += MyData.Instance.feather;
            MyData.Instance.feather = 0;
            if (MyData.Instance.feather_osj_room > max)
            {
                MyData.Instance.feather += MyData.Instance.feather_osj_room - max;
                MyData.Instance.feather_osj_room = max;
            }

            rate = MyData.Instance.feather_osj_room / (float)max;
            trRate.LeanMoveLocalY(-1 + rate, 0.2f);
            tRate.text = $"{(int)(rate * 100)}%";
            DoEvent();
        }
    }
}