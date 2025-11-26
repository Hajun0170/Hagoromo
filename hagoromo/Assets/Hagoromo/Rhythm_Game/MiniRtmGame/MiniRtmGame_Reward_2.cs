using UnityEngine;

public class MiniRtmGame_Reward_2 : MonoBehaviour
{
    [SerializeField] TMPro.TMP_Text txPercent;
    [SerializeField] Transform tPercent;
    MiniRtmGame rtmGame;
    float t;
    void OnEnable()
    {
        if(rtmGame==null)rtmGame = FindFirstObjectByType<MiniRtmGame>();
        t = (int)(rtmGame.t*10)/10.0f;
        txPercent.text
        = $"{t * 100}%";
        tPercent.transform.localPosition
        = new Vector3(-1, 0, 0);
        tPercent.LeanMoveLocalX(-1 + t, 0.5f);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            //깃털 수급
            int reward = (int)(Grader.RewardGrade(t) * Map2Save.Instance.piano_feather_max);
            if (reward > Map2Save.Instance.piano_feather_count)
            {
                MyData.Instance.feather
                += (reward - Map2Save.Instance.piano_feather_count);
                Map2Save.Instance.piano_feather_count = reward;
                Map2Save_Saver.Save();
            }
            var player_Move = FindFirstObjectByType<Player_Move>();
            var player_Command = FindFirstObjectByType<Player_Command>();
            player_Move.enabled = true;
            player_Command.enabled = true;
            gameObject.SetActive(false);
        }
    }
}
