using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="MusicData",menuName ="MusicData",order =1)]
public class MusicData : ScriptableObject
{
    public float pulse = 1;//가장 가까운 노트 사이에 pulse 초만큼 차이가 남
    public string code;
    public NoteData[] notes;
}
