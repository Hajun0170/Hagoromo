using UnityEngine;
using System.Collections; // 꼭 필요
public class Platform_Move : MonoBehaviour
{
    public Transform topPoint;
    public Transform bottomPoint;
    public float moveSpeed = 2f;

    private bool isMoving = false;
    private Vector3 targetPos;
    private bool playerOnPlatform = false;
    private Transform player = null;
    private MonoBehaviour playerControlScript = null; // 제어할 스크립트


    void Update()
    {
        if (!isMoving && playerOnPlatform)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                StartCoroutine(DelayThenStartMove(topPoint.position, 0.3f)); // 0.3초 후 이동 시작
                // targetPos = topPoint.position;
                //StartPlatformMove();
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                 StartCoroutine(DelayThenStartMove(bottomPoint.position, 0.3f)); // 아래로 이동 (짧은 딜레이)
                // targetPos = bottomPoint.position;
                //StartPlatformMove();
            }
        }

        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos) < 0.05f)
            {
                isMoving = false;

                // 이동 종료 후 플레이어 제어 복구
                if (player != null)
                {
                    player.SetParent(null);
                    if (playerControlScript != null)
                        playerControlScript.enabled = true;
                }
            }
        }
    }

    void StartPlatformMove()
    {
        isMoving = true;

        if (player != null)
        {
            // 이동 중 플레이어를 발판 자식으로
            player.SetParent(transform);

            // 플레이어 제어 비활성화 (예: Player_Command, Player_Move 등)
            playerControlScript = player.GetComponent<Player_Move>(); // 또는 Player_Move
            if (playerControlScript != null)
                playerControlScript.enabled = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPlatform = true;
            player = other.transform;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPlatform = false;
            if (player != null && player.parent == transform)
                player.SetParent(null);

            // 이동 중이 아니라면 제어 복구
            if (!isMoving && playerControlScript != null)
                playerControlScript.enabled = true;

            player = null;
        }
    }

    void OnEnable()
    {
        // 플레이어 없어도 강제로 아래로 이동
        player = null;
        playerControlScript = null;
        playerOnPlatform = false;

        // 발판이 활성화되면 자동으로 아래 위치로 이동 시작
        transform.position = topPoint.position; // 위에서 등장하는 느낌
        targetPos = bottomPoint.position;
        isMoving = true;

    }



    IEnumerator DelayThenStartMove(Vector3 destination, float delay)
    {
        yield return new WaitForSeconds(delay); // 점프 모션이 자연스럽게 출력되도록 대기
        targetPos = destination;
        StartPlatformMove();
    }


}
