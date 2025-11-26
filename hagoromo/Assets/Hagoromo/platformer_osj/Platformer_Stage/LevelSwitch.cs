using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Events;
public class LevelSwitch : MonoBehaviour
{
    //라오누가 상호작용할수있는거
    public UnityEvent events;

    public void Invoke() => events.Invoke();

}
