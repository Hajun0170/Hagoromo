[System.Serializable]
public class NoteData
{
    public int position = 0;//0~3
    public double startTime, endTime;
    public bool active = true;//노트 생성 활성화여부
    public bool gone_judge = false;//저지를 했는지 판정

    public int number;//생성시 할당되는 번호, 배열상의 인덱스와 같음
}
