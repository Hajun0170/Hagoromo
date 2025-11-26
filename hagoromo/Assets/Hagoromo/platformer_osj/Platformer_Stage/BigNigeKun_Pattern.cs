using System.Collections;
using UnityEngine;

public class BigNigeKun_Pattern : MonoBehaviour
{

    Transform player;
    NigeKun_Animation anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<NigeKun_Animation>();
        player = GameObject.FindWithTag("Player").transform;
        StartCoroutine(Coroutine());
    }
    bool isLeft = false;
    public bool inSeeing = false;
    //10.58~21

    IEnumerator Coroutine()
    {
        while (true)
        {
            yield return null;
            isLeft = false;
            anim.UpdateState(1);
            transform.LeanMoveX(22.64f, 3)
            .setOnComplete(() => anim.UpdateState(0));
            yield return new WaitForSeconds(5);
            isLeft = true;
            anim.UpdateState(2);
            transform.LeanMoveX(10.58f, 3)
            .setOnComplete(() => anim.UpdateState(0));
            yield return new WaitForSeconds(5);
        }
    }
    void Update()
    {
        bool dir_is_left = (player.position.x < transform.position.x);
        inSeeing = (10.58f <= player.position.x && player.position.x <= 21f&&player.position.y<-14);
        if (dir_is_left == isLeft && inSeeing)
        {
            //감시
            if (Input.GetKey(KeyCode.S))
            {
                //안전
            }
            else
            {
                //딱걸림
                print("GameOver!");
            MyData.Instance.hp = 0;
            LeanTween.cancelAll();
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
       
            }
        }    
    }
}
