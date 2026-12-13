using UnityEngine;
using UnityEngine.InputSystem;

public class SwordScript : MonoBehaviour
{
    private Camera cam;
    public Transform player;
    private float radiusOrbit = 0.5f;
    public bool slashing;
    private PlayerMovement playerMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        playerMovement = FindAnyObjectByType<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseManager.isPaused) return;
        if (playerMovement.gameOver) return;
        if (!slashing)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 mousePos = (Vector2)cam.ScreenToWorldPoint(screenPos);

            Vector2 direction = ((Vector2)mousePos - (Vector2)player.position).normalized;
            transform.position = (Vector2)player.position + (direction * radiusOrbit);

            float angleRad = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 180f;

            transform.rotation = Quaternion.Euler(0f, 0f, angleRad);
        }
    }
}
