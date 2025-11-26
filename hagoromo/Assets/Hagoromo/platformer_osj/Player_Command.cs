using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEditor;
using UnityEngine;

public class Player_Command : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject pulser;
    public Transform pulser_parent;
    void Start()
    {
        player_Move = GetComponent<Player_Move>();
        player_anim = GetComponent<Player_Animation>();

        for (int i = 0; i < 10; i++)
        {
            var obj = Instantiate(pulser);
            obj.transform.SetParent(pulser_parent);
            obj.transform.localPosition = new Vector2((i + 1) * 1.25f, 0);
            obj.SetActive(false);
        }


        iUp = RuntimeManager.CreateInstance(eUp);
        iDown = RuntimeManager.CreateInstance(eDown);
        iLeft = RuntimeManager.CreateInstance(eLeft);
        iRight = RuntimeManager.CreateInstance(eRight);
        iSE = RuntimeManager.CreateInstance(eSE);
    }

    Player_Move player_Move;
    Player_Animation player_anim;
    // Update is called once per frame
    float pulse = 0.5f;
    public List<int> commmand_input = new List<int>();
    public List<COMMAND_CLASS> command_list = new List<COMMAND_CLASS>();

    void FindCommand(List<int> command)
    {
        foreach (var item in command_list)
        {
            if (item.command.Count != command.Count) continue;
            bool flag = false;
            for (int i = 0; i < item.command.Count; i++)
            {
                if (item.command[i] == command[i]) flag = true;
                else
                {
                    flag = false; break;
                }
            }

            if (flag)
            {
                iSE.start();
                SendMessage(item.code);
            }
        }
    }
    void Reset()
    {
        for (int i = 0; i < pulser_parent.childCount; i++)
        {
            var child = pulser_parent.GetChild(i);
            child.gameObject.SetActive(false);
        }
    }
    void AddNoteImg(int a)
    {
        var child = pulser_parent.GetChild(commmand_input.Count - 1).gameObject;
        child.SetActive(true);
        Sprite sprite = null;
        switch (a)
        {
            case 0:
                sprite = LabelData.Instance.GetValue("left_fill").sprite;
                iLeft.start(); break;
            case 1:
                sprite = LabelData.Instance.GetValue("down_fill").sprite;
                iDown.start(); break;
            case 2:
                sprite = LabelData.Instance.GetValue("up_fill").sprite;
                iUp.start(); break;
            case 3:
                sprite = LabelData.Instance.GetValue("right_fill").sprite;
                iRight.start(); break;
        }
        child.GetComponent<SpriteRenderer>().sprite = sprite;
    }
    void SeeBridge()
    {
        StageManager.Instance.OpenBridge();
    }
    void GiveDmg()
    {
        player_anim.UpdateState(5);
        var mobs = FindObjectsByType<Mob>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var item in mobs)
        {
            if (item.atkable)
            {
                item.Attacked((Pulser_Pulse.Instance.isHarmony) ? 2 : 1);
            }
        }
    }
    void SuperJump()
    {
        player_Move.superJump = true;
        player_anim.UpdateState(5);
    }

    void Steal()
    {
        player_anim.UpdateState(5);
        var mobs = FindObjectsByType<Mob>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (var item in mobs)
        {
            if (item.atkable)
            {
                item.Attacked((Pulser_Pulse.Instance.isHarmony) ? 2 : 1, "steal");
            }
        }
    }
    float time = 0;
    public EventReference eLeft, eRight, eUp, eDown, eSE;
    EventInstance iLeft, iRight, iUp, iDown, iSE;
    void AddCommandInput(int a)
    {
        if (commmand_input.Count > 0)
        {
            float gap = Mathf.Abs((Time.time - time) - 0.5f);
            if (gap < 0.3f)
            {
                commmand_input.Add(a);
                AddNoteImg(a);
                time = Time.time;
            }
            else
            {
                Reset();
                commmand_input.Clear();
            }
        }
        else
        {
            commmand_input.Add(a);
            AddNoteImg(a);
            time = Time.time;
        }
    }
    void Update()
    {
        bool inCommand = Input.GetMouseButton(0);

        if (player_Move.enabled == inCommand)
        {
            player_Move.enabled = !inCommand;
        }


        if (!inCommand)
        {
            if (commmand_input.Count > 0)
            {
                FindCommand(commmand_input);
                Reset();
                commmand_input.Clear();
            }
        }
        else
        {

            if (Input.GetKeyDown(KeyCode.A)) AddCommandInput(0);
            if (Input.GetKeyDown(KeyCode.S)) AddCommandInput(1);
            if (Input.GetKeyDown(KeyCode.W)) AddCommandInput(2);
            if (Input.GetKeyDown(KeyCode.D)) AddCommandInput(3);
        }
    }
    // 대쉬 관련 메소드
    float dashEffectOffset = 1.8f;
    public GameObject dashEffect;
    public bool isDashing = false;
    float dashDuration = 0.5f;
    float dashSpeed = 30f;
    Coroutine dashCoroutine; // 중간에 멈추기 가능
    void Dash_Right()
    {
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            isDashing = false;
        }
        dashCoroutine = StartCoroutine(Dash_Right_Coroutine());
    }
    IEnumerator Dash_Right_Coroutine()
    {
        float timer = 0f;

        // 대쉬 이펙트 생성
        if (dashEffect != null)
        {
            var effect = Instantiate(dashEffect, transform.position + new Vector3(-dashEffectOffset, 0, 0), Quaternion.identity);
            effect.GetComponent<SpriteRenderer>().flipX = true; // 이펙트가 왼쪽을 향하도록 설정
        }
        Vector3 direction = new Vector3(1, 0, 0);
        isDashing = true;
        while (timer < dashDuration)
        {
            // Raycast로 충돌 체크 (앞으로 짧게)
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, 0.5f);
            if (hit.collider != null && hit.collider.CompareTag("Ground"))
            {
                StopDash();
                player_Move.BounceBack(direction, 5f);
                yield break; // 코루틴 종료
            }

            player_Move.transform.Translate(direction * dashSpeed * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }
        isDashing = false;
    }
    void Dash_Left()
    {
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            isDashing = false;
        }
        dashCoroutine = StartCoroutine(Dash_Left_Coroutine());
    }
    IEnumerator Dash_Left_Coroutine()
    {
        float timer = 0f;

        // 대쉬 이펙트 생성
        if (dashEffect != null)
        {
            var effect = Instantiate(dashEffect, transform.position + new Vector3(dashEffectOffset, 0, 0), Quaternion.identity);

        }
        Vector3 direction = new Vector3(-1, 0, 0);
        isDashing = true;
        while (timer < dashDuration)
        {
            // Raycast로 충돌 체크 (앞으로 짧게)
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, 0.5f);
            if (hit.collider != null && hit.collider.CompareTag("Ground"))
            {
                StopDash();
                player_Move.BounceBack(direction, 5f);
                yield break; // 코루틴 종료
            }

            player_Move.transform.Translate(direction * dashSpeed * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }
        isDashing = false;
    }
    public void StopDash()
    {
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            isDashing = false;
            dashCoroutine = null;
        }
    }
    // 원거리 공격
    float rangeAttackOffset = 0.7f;
    public GameObject rangeAttackPrefab;
    public GameObject rangeAttackCasting;
    void Range_Attack()
    {
        if (rangeAttackPrefab != null)
        {
            player_Move.BounceBack(Vector2.right * (gameObject.GetComponent<SpriteRenderer>().flipX ? -1 : 1), 5f);
            GameObject AttackCasting = Instantiate(rangeAttackCasting, transform.position, Quaternion.identity);
            var direction = gameObject.GetComponent<SpriteRenderer>().flipX ? -1 : 1;
            GameObject rangeAttack = Instantiate(rangeAttackPrefab, transform.position, Quaternion.identity);
            rangeAttack.GetComponent<RangeAttack>().direction_x = direction;
            if (direction < 0)
            {
                AttackCasting.transform.position += new Vector3(-rangeAttackOffset, 0, 0);
                rangeAttack.transform.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                AttackCasting.transform.position += new Vector3(rangeAttackOffset, 0, 0);
                rangeAttack.transform.localScale = new Vector3(1, 1, 1);
            }
        }
    }
}

[System.Serializable]
public class COMMAND_CLASS
{
    public List<int> command = new List<int>();
    public string code;
}