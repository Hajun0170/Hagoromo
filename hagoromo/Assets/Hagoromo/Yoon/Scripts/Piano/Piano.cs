using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using FMODUnity;
using FMOD.Studio;

public class Piano : MonoBehaviour
{
    public UnityEvent OnPianoCleared; // 피아노 연주 완료 이벤트
    public List<String> pianoSounds; // 도 ~ 시
    List<int> playSounds = new List<int>(); // 연주할 음의 인덱스
    public int playSoundsNumber; // 연주할 음의 개수
    public float playSoundsInterval; // 연주할 음 사이의 간격
    bool isPlaying = false;
    bool isEnd = false; // 플레이어 성공 시
    int currentPlayingIndex = 0; // 현재 연주 중인 playSounds 인덱스
    public EventReference eA, eB, eC, eD, eE, eF, eG;
    EventInstance iA, iB, iC, iD, iE, iF, iG;
    private void Start()
    {
        iA = RuntimeManager.CreateInstance(eA);
        iB = RuntimeManager.CreateInstance(eB);
        iC = RuntimeManager.CreateInstance(eC);
        iD = RuntimeManager.CreateInstance(eD);
        iE = RuntimeManager.CreateInstance(eE);
        iF = RuntimeManager.CreateInstance(eF);
        iG = RuntimeManager.CreateInstance(eG);
        for (int i = 0; i < playSoundsNumber; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, pianoSounds.Count);
            playSounds.Add(randomIndex);
        }
    }
    IEnumerator PlayMusicCoroutine() // 코루틴으로 음악 연주
    {
        if (isPlaying || isEnd) yield break;
        isPlaying = true;
        for (int i = 0; i < playSoundsNumber; i++)
        {
            if (i < pianoSounds.Count)
            {
                switch (playSounds[i])
                {
                    case 0: iA.start(); break; 
                    case 1: iB.start(); break; 
                    case 2: iC.start(); break; 
                    case 3: iD.start(); break; 
                    case 4: iE.start(); break; 
                    case 5: iF.start(); break; 
                    case 6: iG.start(); break; 
                }
            }
            yield return new WaitForSeconds(playSoundsInterval);
        }
        isPlaying = false;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(PlayMusicCoroutine());
        }
    }
    public void ComparePianoKey(int idx)
    {
        if (idx == playSounds[currentPlayingIndex])
        {
            currentPlayingIndex++;
            if (currentPlayingIndex >= playSounds.Count) // 다 맞은 경우
            {
                OnPianoCleared?.Invoke();
                isEnd = true;
                StopAllCoroutines();
            }
        }
        else
        {
            // 틀린 경우, 초기화
            currentPlayingIndex = 0;
        }
    }
}
