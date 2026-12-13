using System.Collections;
using UnityEngine;
using DG.Tweening;

public class Enemy1HitObject : MonoBehaviour
{
    private BoxCollider2D boxColldier;
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxColldier = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(ObjectActions());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private IEnumerator ObjectActions()
    {
        FadeOut();
        yield return new WaitForSeconds(0.5f);
        boxColldier.enabled = false;
        yield return new WaitForSeconds(0.5f);
        spriteRenderer.DOKill();
        Destroy(gameObject);
    }
    public void FadeOut()
    {
        spriteRenderer.DOFade(0f, 1f);
    }
}
