using DG.Tweening;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private InputAction moveAction;
    private InputAction jumpAction;
    public InputAction attackAction;
    private InputAction rollAction;
    public Rigidbody2D rb;
    private PlayerInput playerInput;
    private CameraShake cameraShake;
    private EventManager eventManager;
    public BoxCollider2D slashHitbox;
    private SpriteRenderer spriteRenderer;
    public Animator animator;
    private Vector2 movement;
    public float speed = 7f;
    private float acceleration = 110f;
    public int facingDirection = 1;

    [Header("ground check")]
    public Vector2 boxSize;
    public float castDistance;
    public LayerMask groundLayer;
    [Header("Attack variables")]
    public bool canSlash = true;
    public Animator slashAnimator;
    private SlashHitboxScript slashHitboxScript;
    private int slashAnimNumber = 1;
    private int swordAnimNumber = 1;
    public Animator swordAnimator;
    public int lives = 5;
    public bool gameOver;

    private float dashEffectDuration = 0.25f;
    private int hitEffectAmount = Shader.PropertyToID("_HitEffectAmount");
    private float lerpAmount;
    private Material material;
    public ParticleSystem[] particles;
    private PauseManager pauseManager;

    [Header("dashing stuff")]
    private Vector2 dashingDirection;
    private bool canRoll = true;
    private bool isRolling;
    private float rollVelocity = 30f;
    public AudioSource[] sounds;
    private float maxPitch = 1.1f;
    private float minPitch = 0.8f;
    public AudioClip walkClip;
    private bool playingWalkSFX;
    public AudioClip swingClip;
    public AudioClip rollClip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseManager = FindAnyObjectByType<PauseManager>();
        playerInput = GetComponent<PlayerInput>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        material = spriteRenderer.material;
        moveAction = playerInput.actions.FindAction("Move");
        jumpAction = playerInput.actions.FindAction("Jump");
        rollAction = playerInput.actions.FindAction("Roll");
        attackAction = playerInput.actions.FindAction("Attack");
        cameraShake = FindAnyObjectByType<CameraShake>();
        slashHitboxScript = FindAnyObjectByType<SlashHitboxScript>();
        eventManager = FindAnyObjectByType<EventManager>();
        slashHitbox.enabled = false;
        playerInput.SwitchCurrentActionMap("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseManager.isPaused) return;
        if (gameOver) return;
        animator.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocity.x));
        animator.SetFloat("yVelocity",Mathf.Abs (rb.linearVelocity.y));
        Vector2 horizontal = moveAction.ReadValue<Vector2>();
        movement = moveAction.ReadValue<Vector2>();
        if (horizontal.x > .1f && facingDirection < 0f || horizontal.x < -.1f && facingDirection > 0f)
        {
            FlipSprite();

        }

        //slashing shit
        if(attackAction.WasPressedThisFrame() && canSlash)
        {
            PlayRandomSwing();
            if (slashAnimNumber == 1)
            {
                slashAnimator.SetTrigger("slash");
            }
            if(slashAnimNumber == 2)
            {
                slashAnimator.SetTrigger("slash2");
            }
            if(slashAnimNumber == 3)
            {
                slashAnimator.SetTrigger("slash3");
                slashAnimNumber = 0;
            }
            if(swordAnimNumber == 1)
            {
                swordAnimator.SetTrigger("slash1");
            }
            if(swordAnimNumber == 2)
            {
                swordAnimator.SetTrigger("slash2");
                swordAnimNumber = 0;
            }
            StartCoroutine(SlashAction());
        }

        //roll actions
        if(rollAction.WasPressedThisFrame() && canRoll)
        {
            PlayRandomRoll();
            animator.SetTrigger("roll");
            Vector2 inputDirection = moveAction.ReadValue<Vector2>();
            dashingDirection = inputDirection.normalized;
            canRoll = false;
            isRolling = true;
            if (dashingDirection == Vector2.zero)
            {
                dashingDirection = new Vector2(facingDirection, 0);
            }
            StartCoroutine(StopRolling());
            if(isRolling)
            {
                rb.linearVelocity = dashingDirection * rollVelocity;
                rb.AddForce(dashingDirection);
                return;
            }
        }

        if(lives <= 1)
        {
            if (!particles[0].isPlaying)
            {
                particles[0].Play();
            }
        }
        else if (lives >= 3)
        {
            if (particles[0].isPlaying)
            {
                particles[0].Stop();
            }
        }

        //sounds
        if(rb.linearVelocity.magnitude > 0 && !playingWalkSFX)
        {
            StartCoroutine(WalkSFX());
            playingWalkSFX = true;
        }
        else if(rb.linearVelocity.magnitude == 0)
        {
            sounds[1].Stop();
            playingWalkSFX = false;
        }
    }
    private IEnumerator StopRolling()
    {
        yield return new WaitForSeconds(0.5f);
        rb.linearVelocity = Vector2.zero;
        canRoll = true;
        isRolling = false;
    }
    private IEnumerator SlashAction()
    {
        slashHitboxScript.slashing = true;
        slashHitbox.enabled = true;
        canSlash = false;
        yield return new WaitForSeconds(0.2f);
        swordAnimNumber++;
        slashAnimNumber++;
        slashHitboxScript.slashing = false;
        canSlash = true;
        slashHitbox.enabled = false;
    }
    
    private void FixedUpdate()
    {
        if (PauseManager.isPaused) return;
        if (gameOver) return;
        //movent fr fr lol
        if (movement.x > 0.1f)
        {
            float smoothStartRight = Mathf.MoveTowards(rb.linearVelocity.x, speed, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(smoothStartRight, rb.linearVelocity.y);
        }
        if (movement.x < -0.1f)
        {
            float smoothStartLeft = Mathf.MoveTowards(rb.linearVelocity.x, -speed, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(smoothStartLeft, rb.linearVelocity.y);
        }
        if (movement.y > 0.1f)
        {
            float smoothStartUp = Mathf.MoveTowards(rb.linearVelocity.y, speed, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, smoothStartUp);
        }
        if (movement.y < -0.1f)
        {
            float smoothStartDown = Mathf.MoveTowards(rb.linearVelocity.y, -speed, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, smoothStartDown);
        }
        //stop
        if (movement.x == 0f)
        {
            float smoothStop = Mathf.MoveTowards(rb.linearVelocity.x, 0f, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(smoothStop, rb.linearVelocity.y);
        }
        if (movement.y == 0f)
        {
            float smoothStop = Mathf.MoveTowards(rb.linearVelocity.y, 0f, acceleration * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, smoothStop);
        }
    }
    private IEnumerator WalkSFX()
    {
        while(rb.linearVelocity != Vector2.zero && playingWalkSFX)
        {
            PlayRandomWalk();
            yield return new WaitForSeconds(0.3f);
        }
    }
    public void PlayRandomWalk()
    {
        sounds[1].pitch = Random.Range(minPitch, maxPitch);
        sounds[1].PlayOneShot(walkClip);
    }
    private void PlayRandomSwing()
    {
        sounds[2].pitch = Random.Range(minPitch, maxPitch);
        sounds[2].PlayOneShot(swingClip);
    }
    private void PlayRandomRoll()
    {
        sounds[3].pitch = Random.Range(minPitch, maxPitch);
        sounds[3].PlayOneShot(rollClip);
    }
    void FlipSprite()
    {
        facingDirection *= -1;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Hazard"))
        {
            sounds[0].Play();
            DOTween.To(GetLerpValue, SetLerpValue, 1f, dashEffectDuration).OnUpdate(OnLerpUpdate).OnComplete(OnLerpComplete);
            lives--;
            cameraShake.StartCoroutine(cameraShake.Shaking());
            if (lives <= 0 && !gameOver)
            {
                GameOver();
            }
        }
    }
    private void GameOver()
    {
        cameraShake.StartCoroutine(cameraShake.SuperShake());
        gameOver = true;
        animator.SetTrigger("dead");
        playerInput.SwitchCurrentActionMap("UI");
        rb.linearVelocity = Vector2.zero;
        movement = Vector2.zero;
        eventManager.StartCoroutine(eventManager.DeathStats());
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
