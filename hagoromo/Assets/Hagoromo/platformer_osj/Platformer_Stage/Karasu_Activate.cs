using UnityEngine;

public class Karasu_Activate : MonoBehaviour
{
    public GameObject wall1, wall2, gLight;

    public void Activate()
    {
        wall1.SetActive(false);
        wall2.SetActive(false);
        gLight.SetActive(true);
    }
}
