using UnityEngine;
using FMODUnity;
using FMOD.Studio;
public class EarTest_Red : MonoBehaviour
{
    public void Init(EventReference e)
    {
        instance = RuntimeManager.CreateInstance(e);
    }
    EventInstance instance;

    InArea inArea;

    void Start()
    {
        inArea = GetComponent<InArea>();
    }
    void Update()
    {
        if (inArea.inArea && Input.GetKeyDown(KeyCode.S))
        {
            instance.start();
        }
    }
}

