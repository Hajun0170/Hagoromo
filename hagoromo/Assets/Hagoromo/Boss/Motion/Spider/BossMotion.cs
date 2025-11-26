using System.Collections;
using UnityEngine;

public class BossMotion  : MonoBehaviour
{
   [Header("Animator & States")]
    public Animator animator;              // 애니메이터
    [Tooltip("Animator의 '상태 이름'을 순서대로 적기 (공백/대소문자 동일)")]
    public string[] stateOrder;            // 예: Boss_Idle, Boss_Up, Boss_Beam, Boss_Pull, Boss_Attack 1, Boss_Attack 2

    [Header("Playback")]
    public bool playOnStart = true;        // 시작 시 자동 재생
    public bool loop = false;              // 끝나면 처음부터 반복
    public float crossFade = 0.1f;         // 전환 페이드
    public bool waitByClipLength = true;   // 클립 길이로 대기? (false면 normalizedTime으로 끝까지 체크)
    public float defaultWait = 1f;         // 클립 못 찾았을 때 대기 시간

    Coroutine routine;

    void Awake()
    {
        if (!animator) animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (playOnStart) StartSequence();
    }

    public void StartSequence()
    {
        StopSequence();
        routine = StartCoroutine(CoSequence());
    }

    public void StopSequence()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
    }

    public void PlayState(string stateName)
    {
        // 레이어 0, 타임 0부터
        animator.CrossFade(stateName, crossFade, 0, 0f);
    }

    public void PlayIndex(int index)
    {
        if (stateOrder == null || index < 0 || index >= stateOrder.Length) return;
        PlayState(stateOrder[index]);
    }

    IEnumerator CoSequence()
    {
        if (animator == null || stateOrder == null || stateOrder.Length == 0) yield break;

        int i = 0;
        while (true)
        {
            string stateName = stateOrder[i];
            // 상태 호출
            animator.CrossFade(stateName, crossFade, 0, 0f);

            // 상태가 잡힐 때까지 한두 프레임 대기
            yield return null;
            float guard = 0f;
            while (!animator.GetCurrentAnimatorStateInfo(0).IsName(stateName) && guard < 0.5f)
            {
                guard += Time.deltaTime;
                yield return null;
            }

            if (waitByClipLength)
            {
                // 클립 길이로 대기
                float len = GetClipLength(stateName);
                yield return new WaitForSeconds(Mathf.Max(0.01f, len - crossFade));
            }
            else
            {
                // 실제 재생 상태가 끝날 때까지(normalizedTime >= 1) 대기
                while (animator.GetCurrentAnimatorStateInfo(0).IsName(stateName) &&
                       animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.999f)
                {
                    yield return null;
                }
            }

            // 다음
            i++;
            if (i >= stateOrder.Length)
            {
                if (loop) i = 0;
                else break;
            }
        }
        routine = null;
    }

    float GetClipLength(string stateName)
    {
        if (animator.runtimeAnimatorController != null)
        {
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == stateName) return clip.length;
            }
        }
        return defaultWait;
    }
}
