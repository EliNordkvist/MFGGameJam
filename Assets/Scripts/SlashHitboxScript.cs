using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class SlashHitboxScript : MonoBehaviour
{
    private Camera cam;
    public Transform player;
    private float radiusOrbit = 1.5f;
    public bool slashing;

    private float dashEffectDuration = 0.25f;
    private int hitEffectAmount = Shader.PropertyToID("_HitEffectAmount");
    private SpriteRenderer spriteRenderer;
    private float lerpAmount;
    private Material material;
    private PlayerMovement playerMovement;
    public float slashSizeX = 1f;
    public float slashSizeY = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        material = spriteRenderer.material;
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        slashSizeX = transform.localScale.x;
        slashSizeY = transform.localScale.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseManager.isPaused) return;
        if (playerMovement.gameOver) return;
        transform.localScale = new Vector3(slashSizeX, slashSizeY, transform.localScale.z);
        if (!slashing)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 mousePos = (Vector2)cam.ScreenToWorldPoint(screenPos);

            Vector2 direction = ((Vector2)mousePos - (Vector2)player.position).normalized;
            transform.position = (Vector2)player.position + (direction * radiusOrbit);

            float angleRad = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

            transform.rotation = Quaternion.Euler(0f, 0f, angleRad);
        }

        if (playerMovement.attackAction.WasPressedThisFrame())
        {
            lerpAmount = 0f;
            DOTween.To(GetLerpValue, SetLerpValue, 1f, dashEffectDuration).OnUpdate(OnLerpUpdate).OnComplete(OnLerpComplete);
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
