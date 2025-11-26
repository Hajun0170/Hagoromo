using UnityEngine;
using System.Collections;

public class BossWebAscend : MonoBehaviour
{
    [Header("Refs")]
    public Transform bossBody;          // 보스 본체 Transform
    public Animator bossAnim;           // 보스 애니메이터
    public GameObject webPrefab;        // 거미줄 프리팹
    public Transform webSpawnPoint;     // 거미줄이 나올 위치

    [Header("Settings")]
    public float webGrowTime = 1.5f;    // 거미줄이 뻗는 시간
    public float ascendHeight = 15f;    // 보스가 올라갈 높이
    public float ascendTime = 1.5f;     // 보스가 올라가는 시간
    public float stayDuration = 2f;     // 올라가서 머무는 시간
    public float descendTime = 1.5f;    // 내려오는 시간

    GameObject activeWeb;

    void OnEnable()
    {
        StartCoroutine(CoAscendSequence());
    }

    IEnumerator CoAscendSequence()
    {
        // 1) 경고 모션 (텔레그래프)
        if (bossAnim) bossAnim.SetTrigger("Telegraph");
        yield return new WaitForSeconds(0.5f);

        // 2) 거미줄 생성
        activeWeb = Instantiate(webPrefab, webSpawnPoint.position, Quaternion.identity);
        activeWeb.transform.SetParent(bossBody, worldPositionStays: true);
        activeWeb.transform.localScale = new Vector3(1, 0, 1); // 길이 0에서 시작

        // 거미줄 길이 늘리기
        LeanTween.scaleY(activeWeb, 1f, webGrowTime).setEaseOutQuad();

        // 3) 보스 위로 이동
        if (bossAnim) bossAnim.SetTrigger("Web_Up");
        LeanTween.moveY(bossBody.gameObject, bossBody.position.y + ascendHeight, ascendTime)
                 .setEaseOutQuad();

        yield return new WaitForSeconds(ascendTime + stayDuration);

        // 4) 보스 내려오기
        if (bossAnim) bossAnim.SetTrigger("Web_Down");
        LeanTween.moveY(bossBody.gameObject, bossBody.position.y, descendTime)
                 .setEaseInQuad();

        // 거미줄 줄어들면서 제거
        LeanTween.scaleY(activeWeb, 0f, descendTime)
                 .setEaseInQuad()
                 .setOnComplete(() => Destroy(activeWeb));
    }
}
