using UnityEngine;
using FMOD.Studio;
using FMODUnity;
public class LobbyManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneSaver.SaveSceneNumber();
        Bus masterBus = RuntimeManager.GetBus("bus:/");
        masterBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
        if (Map1Save.Instance.Clear) gdoor2.SetActive(true);
        if (Map2Save.Instance.Clear) gdoor3.SetActive(true);
        //gdoor4는 Map3Save로 염.그리고 신성력보너스가 0보다 커야함
        if(Map3Save.Instance.Clear&&Grader.ScoreBonus(MyData.Instance.goddess/14.0f)>0)gdoor4.SetActive(true);
    }

    [SerializeField] GameObject gdoor2, gdoor3,gdoor4;
}
