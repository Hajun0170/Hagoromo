using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class RtmManager : MonoBehaviour
{
    public void Init(MusicData data)
    {
        var notesData = data.notes
        .OrderBy(note => note.startTime);
        print(notesData);
        StartCoroutine(RtmCoroutine(notesData.ToArray()));
    }
    double ESP = 0.1d;
    IEnumerator RtmCoroutine(NoteData[] data)
    {
        List<GameObject> noteblock = new List<GameObject>();
        for (int i = 0; i < data.Length; i++)
        {
            var obj = Instantiate(pNote);
            obj.SetActive(false);
            noteblock.Add(obj);

            data[i].gone_judge = false;
        }
        time = Time.timeAsDouble;
        while (true)
        {
            yield return null;
            for (int i = 0; i < data.Length; i++)
            {
                var item = data[i];
                if (item.active == false || item.gone_judge == true) continue;
                double targetTime = item.startTime - 0.5d;
                double dist = (targetTime > Time.timeAsDouble-time) ? targetTime - (Time.timeAsDouble-time) : (Time.timeAsDouble-time)  - targetTime;
                if (dist <= ESP)
                {
                    StartCoroutine(NoteCoroutine(noteblock[i], item));
                    item.gone_judge = true;
                }
            }
            
        }
    }
    IEnumerator NoteCoroutine(GameObject note, NoteData data)
    {
        note.SetActive(true);
        note.transform.position = new Vector3(data.position * 3 - 7.5f, 30, 0);
        note.LeanMoveY(0, 0.5f);
        yield return new WaitForSeconds(0.5f);
        while (true)
        {
            yield return null;
            if (Time.timeAsDouble - time > data.endTime)
            {
                print("time over");
                break;
            }
            var key = KeyCode.Alpha1 + data.position;
            if (Input.GetKey(key))
            {
                var delay = (Time.timeAsDouble - time - data.startTime) / (data.endTime - data.startTime)*100;
                if (delay <= 15)
                {
                    print("perfect");
                }
                else
                {
                    print("Normal");
                }
                break;
            }
        }
        note.SetActive(false);
    }
    double time;
    [SerializeField] Transform NoteParent;
    [SerializeField] GameObject pNote;
    [SerializeField] MusicData mData;
    private void Start()
    {
        if (mData != null) Init(mData);
        //0.5+(endTime-startTime)
    }
}
