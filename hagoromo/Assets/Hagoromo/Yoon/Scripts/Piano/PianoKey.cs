using System;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class PianoKey : MonoBehaviour
{
    Vector3 originalPosition;
    public Transform pressedPosition;
    public Piano piano;
    public GameObject explain;
    public int keyIndex;
    bool isPlayerInRange = false;
    bool isEnd = false;
    public EventReference audio;
    EventInstance audioInstance;
    void Start()
    {
        originalPosition = transform.position;
        explain.SetActive(false);
        audioInstance = RuntimeManager.CreateInstance(audio);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S) && isPlayerInRange)
        {
            if (isEnd) return;
            PlaySound();
            piano.ComparePianoKey(keyIndex);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isEnd) return;
        if (collision.CompareTag("Player")) isPlayerInRange = true;
        if (explain != null) explain.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (isEnd) return;
        if (collision.CompareTag("Player")) isPlayerInRange = false;
        if (explain != null) explain.SetActive(false);
    }

    void PlaySound()
    {
        audioInstance.start();

        if (pressedPosition != null)
            transform.position = pressedPosition.position;

        CancelInvoke(nameof(ResetPosition));  // 중복 호출 방지
        Invoke(nameof(ResetPosition), 0.3f);
    }

    void ResetPosition()
    {
        transform.position = originalPosition;       // 저장해둔 좌표로 복귀
    }
    public void SetEndState(bool endState)
    {
        isEnd = endState;
        if (isEnd)
        {
            Destroy(explain);
        }
    }
}

