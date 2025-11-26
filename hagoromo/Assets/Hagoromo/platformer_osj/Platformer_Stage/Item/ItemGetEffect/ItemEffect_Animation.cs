using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemEffect_Animation : MonoBehaviour
{
    SpriteRenderer sr;
    Transform tPlayer;
    public List<Sprite> sprites = new List<Sprite>();
    void Start()
    {
        tPlayer = GameObject.FindWithTag("Player").transform;
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(Coroutine());
    }
    float delay = 0.05f;
    IEnumerator Coroutine()
    {
        for (int i = 0; i < sprites.Count; i++)
        {
            sr.sprite = sprites[sprites.Count - 1 - i];
            transform.position = Vector3.MoveTowards(transform.position, tPlayer.position, Time.deltaTime * 30);
            yield return new WaitForSeconds(delay);
            
        }
        StopAllCoroutines();
        Destroy(gameObject);
    }
}
