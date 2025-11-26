using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

public class Feather_Charge_Yoon : MonoBehaviour
{
    InArea inArea;
    public List<ChargeEvent> c_events = new List<ChargeEvent>();
    public UnityEvent unlockSecretRooms;
    bool isUnlock = false;
    public GameObject explain;
    void Start()
    {
        inArea = GetComponent<InArea>();

        rate = MyData.Instance.feather_ysh_room / (float)max;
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
    int max = 8;

    [SerializeField] TMPro.TMP_Text tRate;
    [SerializeField] Transform trRate;
    void Update()
    {
        if (inArea.inArea && Input.GetKeyDown(KeyCode.S))
        {
            MyData.Instance.feather_ysh_room += MyData.Instance.feather;
            MyData.Instance.feather = 0;
            if (MyData.Instance.feather_ysh_room > max)
            {
                MyData.Instance.feather += MyData.Instance.feather_ysh_room - max;
                MyData.Instance.feather_ysh_room = max;
            }

            rate = MyData.Instance.feather_ysh_room / (float)max;
            if (rate >= 0.8 && !isUnlock)
            {
                unlockSecretRooms?.Invoke();
                isUnlock = true;
            }
            if(rate >= 0.49)
            {
                Map1Save.Instance.Clear = true;
            }
            trRate.LeanMoveLocalY(-1 + rate, 0.2f);
            tRate.text = $"{(int)(rate * 100)}%";
            DoEvent();
            Map1Save_Saver.Save(); // Save the state
        }
        else if (!inArea.inArea)
        {
            explain.SetActive(false);
        }
    }
}
