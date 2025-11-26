using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class Player_Manager : MonoBehaviour
{
    // ── Singleton ───────────────────────────────────────────────────────────────
    public static Player_Manager gInstance;

    // ── Config ─────────────────────────────────────────────────────────────────
    [Header("HP Settings")]
    public int iHpStart = 3;
    public bool bResetHpOnSceneStart = true;

    [Header("Death UI & Flow")]
    public GameObject goDeathPanel;
    public float fDeathDelay = 2f;
    public string sReturnSceneName = "";

    [Header("Events (Optional)")]
    public UnityEvent eOnDeath;

    [Header("Pause Settings")]
    public bool bPauseOnDeath = true;

    [Header("Invincible Settings")]
    public float fInvincibleTime = 2f;       // 무적 시간
    public float fFlashInterval = 0.2f;      // 깜빡임 속도
    public SpriteRenderer srPlayer;          // 플레이어 스프라이트 (인스펙터에서 할당)

    // ── State ──────────────────────────────────────────────────────────────────
    private bool bDead = false;
    private bool bInvincible = false;

    // ── LifeCycle ──────────────────────────────────────────────────────────────


    // ── Public API ──────────────────────────────────────────────────────────────

    public void TakeDamage(int iDamage = 1)
    {
        if (bInvincible) return; // 무적이면 무시
        MyData.Instance.hp -= Mathf.Abs(iDamage);
        StartCoroutine(CoInvincible()); // 피격 연출 + 무적 시작   
    }

    public void Heal(int iAmount = 1)
    {
        MyData.Instance.hp += Mathf.Abs(iAmount);
    }

    // ── Internal ───────────────────────────────────────────────────────────────

    /*
    System.Collections.IEnumerator CoReturnAfterDelay()
    {
        float fWaitUntil = Time.realtimeSinceStartup + Mathf.Max(0f, fDeathDelay);
        while (Time.realtimeSinceStartup < fWaitUntil)
            yield return null;

        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(sReturnSceneName))
            SceneManager.LoadScene(sReturnSceneName);
        else if (iReturnSceneBuildIndex >= 0)
            SceneManager.LoadScene(iReturnSceneBuildIndex);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    */
    // ── Invincible Coroutine ────────────────────────────────────────────────────
    System.Collections.IEnumerator CoInvincible()
    {
        bInvincible = true;

        float t = 0f;
        bool visible = true;
        while (t < fInvincibleTime)
        {
            if (srPlayer != null)
            {
                visible = !visible;
                srPlayer.enabled = visible;
            }
            yield return new WaitForSeconds(fFlashInterval);
            t += fFlashInterval;
        }

        if (srPlayer != null)
            srPlayer.enabled = true;

        bInvincible = false;
    }
}
