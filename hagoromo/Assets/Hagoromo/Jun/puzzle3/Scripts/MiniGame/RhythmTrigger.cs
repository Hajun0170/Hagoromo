// RhythmTrigger.cs: 플레이어 입장 후 E키로 발동
using UnityEngine;

public class RhythmTrigger : MonoBehaviour
{
    public RhythmZone zone;
    private bool bPlayerInZone = false;

    [Header("Sprite Hint")]
    public SpriteRenderer hintSprite;    // 비활성화된 스프라이트
    public KeyCode dismissKey = KeyCode.S; // 누르면 힌트 숨김
    public bool showOnceEver = true;     // true면 이 트리거에서 단 1회만 표시

    private bool inZone = false;
    private bool hintVisible = false;
    private bool alreadyShown = false;   // showOnceEver용 플래그

    void Start()
    {
        if (hintSprite != null) hintSprite.enabled = false; // 시작 시 반드시 숨김
    }

    void Update()
    {
        if (bPlayerInZone && Input.GetKeyDown(KeyCode.S) && !zone.IsCompleted()) //
        {
            RhythmManager.Instance.StartRhythmMode(zone);

             if (TryGetComponent<Collider2D>(out var col))
                col.enabled = false;
            enabled = false; // 이 스크립트 Update 중단
        }

        // 힌트가 보이는 동안 지정 키를 누르면 숨김
        if (hintVisible && Input.GetKeyDown(dismissKey))
        {
            HideHint();
            if (showOnceEver) alreadyShown = true; // 이후엔 다시 안 보이게
        }

        
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) bPlayerInZone = true;

        // 힌트 스프라이트 표시 (한 번만 표시 옵션 적용)
        if (hintSprite != null && (!showOnceEver || !alreadyShown))
        {
            hintSprite.enabled = true;
            hintVisible = true;
        }

    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) bPlayerInZone = false;

         // 영역을 벗어나면 힌트 자동 숨김
        if (hintVisible) HideHint();
    }
    
      private void HideHint()
    {
        if (hintSprite != null) hintSprite.enabled = false;
        hintVisible = false;
    }
}
