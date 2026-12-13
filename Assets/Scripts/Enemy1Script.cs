using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.Events;

public class Enemy1Script : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform playerTransform;
    private GameObject playerObject;
    private float speed = 4f;
    private float attackSpeed = 5f;
    private bool alive = true;
    private Vector2 lastPosition;
    private Vector2 moveDirection;
    private SpriteRenderer spriteRenderer;
    private InPlayerRadiusScript radiusCheck;
    public GameObject hitObjPrefab;
    private bool attacking;
    public Animator animator;
    private int health = 2;
    private bool gotHit = false;
    private EventManager eventManager;
    private float kbStrength = 15f;
    private CameraShake cameraShake;

    private float dashEffectDuration = 0.25f;
    private int hitEffectAmount = Shader.PropertyToID("_HitEffectAmount");
    private float lerpAmount;
    private Material material;
    public ParticleSystem bloodParticle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eventManager = FindAnyObjectByType<EventManager>();
        playerObject = GameObject.FindWithTag("Player");
        radiusCheck = GetComponentInChildren<InPlayerRadiusScript>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        cameraShake = FindAnyObjectByType<CameraShake>();
        material = spriteRenderer.material;
        rb = GetComponent<Rigidbody2D>();
        GameObject playerObj = GameObject.FindWithTag("Player");
        if(playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        lastPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 currentPosition = transform.position;
        if (playerTransform != null && alive && !radiusCheck.inPlayerRadius && !attacking)
        {
            transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, speed * Time.deltaTime);
        }
        //sprite flippptpp
        Vector2 delta = currentPosition - lastPosition;
        if(delta.sqrMagnitude > 0.0001f)
        {
            moveDirection = delta.normalized;
        }
        lastPosition = currentPosition;
        if(delta.x > 0.001 && !gotHit)
        {
            spriteRenderer.flipX = false;
        }
        if(delta.x < -0.001 && !gotHit)
        {
            spriteRenderer.flipX = true;
        }

        //attacks when in radius
        if(radiusCheck != null)
        {
            if(radiusCheck.inPlayerRadius && !attacking && alive)
            {
                StartCoroutine(HitAttack());
            }
        }
        else if(radiusCheck == null)
        {
            Debug.Log("radius check is null!!111!!!");
        }

        //collision stuff
        if (health == 0 && alive)
        {
            StartCoroutine(DeathActions());
        }
    }
    private IEnumerator HitAttack()
    {
        attacking = true;
        animator.SetTrigger("idle");
        yield return new WaitForSeconds(0.5f);
        if(alive)
        {
            animator.SetTrigger("slash");
            GameObject spawnedObj = Instantiate(hitObjPrefab, transform.position, Quaternion.identity);
            Vector3 direction = playerObject.transform.position - spawnedObj.transform.position;
            spawnedObj.GetComponent<Rigidbody2D>().linearVelocity = direction * attackSpeed;
            spawnedObj.transform.up = playerTransform.position - transform.position;
            attacking = false;
        }
    }
    private IEnumerator DeathActions()
    {
        bloodParticle.Play();
        cameraShake.StartCoroutine(cameraShake.Shaking());
        eventManager.points += 50;
        eventManager.enemiesKilledTot++;
        alive = false;
        animator.SetBool("dead", true);
        lerpAmount = 0f;
        DOTween.To(GetLerpValue, SetLerpValue, 1f, dashEffectDuration).OnUpdate(OnLerpUpdate).OnComplete(OnLerpComplete);
        yield return new WaitForSeconds(4f);
        if(spriteRenderer != null)
        {
            spriteRenderer.DOFade(0f, 2f).SetLink(gameObject).OnComplete(() => Destroy(gameObject));
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private IEnumerator GotHit()
    {
        bloodParticle.Play();
        gotHit = true;
        health -= 1;
        lerpAmount = 0f;
        DOTween.To(GetLerpValue, SetLerpValue, 1f, dashEffectDuration).OnUpdate(OnLerpUpdate).OnComplete(OnLerpComplete);
        Vector2 direction = (transform.position - playerTransform.transform.position).normalized;
        rb.AddForce(direction * kbStrength, ForceMode2D.Impulse);
        yield return new WaitForSeconds(0.2f);
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(0.3f);
        gotHit = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("SlashHitbox"))
        {
            if(health >= 1 && !gotHit)
            {
                StartCoroutine(GotHit());
            }
        }
    }


    private void OnLerpComplete()
    {
        DOTween.To(GetLerpValue, SetLerpValue, 0f, dashEffectDuration).OnUpdate(OnLerpUpdate);
    }
    private void OnLerpUpdate()
    {
        material.SetFloat(hitEffectAmount, GetLerpValue());
    }
    private float GetLerpValue()
    {
        return lerpAmount;
    }
    private void SetLerpValue(float newValue)
    {
        lerpAmount = newValue;
    }
}
