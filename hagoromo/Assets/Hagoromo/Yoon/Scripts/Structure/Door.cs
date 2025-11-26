using UnityEngine;

public class Door : MonoBehaviour
{
    public float upDistance;
    public bool isOpen;
    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        LeanTween.moveLocalY(gameObject, transform.localPosition.y + upDistance, 1.5f).setEase(LeanTweenType.easeOutBounce);
    }
}