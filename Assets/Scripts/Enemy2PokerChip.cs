using DG.Tweening;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Enemy2PokerChip : MonoBehaviour
{
    private CapsuleCollider2D capsuleCollder;
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        capsuleCollder = GetComponent<CapsuleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(ObjectActions());
    }

    // Update is called once per frame
    void Update()
    {

    }
    private IEnumerator ObjectActions()
    {
        yield return new WaitForSeconds(3f);
        capsuleCollder.enabled = false;
        Fade();
        yield return new WaitForSeconds(1f);
        spriteRenderer.DOKill();
        Destroy(gameObject);
    }
    private void Fade()
    {
        spriteRenderer.DOFade(0f, 1f);
    }
}
