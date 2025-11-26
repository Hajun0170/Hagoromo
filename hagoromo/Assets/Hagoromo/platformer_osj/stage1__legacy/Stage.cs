using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Stage : MonoBehaviour
{
    [SerializeField] Transform tDoor1,tDoor2;
    public Player_Move player_Move;
    public Laonnu_Following laonnu_Following;
    void Start()
    {
        player_Move.enabled = false;
        player_Move.GetComponent<Player_Command>().enabled = false;
        laonnu_Following.enabled = false;
        laonnu_Following.GetComponent<Laonnu_Fly>().enabled = false;
    }
    public void EndFirstMeet()
    {
        player_Move.enabled = true;
        player_Move.GetComponent<Player_Command>().enabled = true;
        laonnu_Following.enabled = true;
        laonnu_Following.GetComponent<Laonnu_Fly>().enabled = true;
        OpenDoor1();
    }
    public Light2D l1, l2;
    public void OpenDoor1()
    {
        l1.enabled = true;
        l2.enabled = true;
        tDoor1.LeanMoveY(2, 0.2f);
        Invoke("InMobRoom", 1);
    }
    public Light2D l3, l4;
    public void OpenDoor2()
    {
        l3.enabled = true;
        l4.enabled = true;
        tDoor2.LeanMoveY(2, 0.2f);
    }
    public RtmPattern mob1;
    void InMobRoom()
    {
        mob1.GetEnemy();
    }
    public int[] signal = { 0, 0, 0, 0 };
    public void SetTorch(int i, int A)
    {
        signal[i] = A;
        if (signal[0]==0 && signal[1]==1 && signal[2]==1 && signal[3]==0)
        {
            print("Seiko");
            tDoor2.LeanMoveY(2, 0.2f);
        }
    }
}
