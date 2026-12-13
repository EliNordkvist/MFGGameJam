using DG.Tweening.Core.Easing;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using static UnityEngine.Timeline.DirectorControlPlayable;

public class PauseManager : MonoBehaviour
{
    [Header("pauze shit")]
    public static bool isPaused { get; private set; }
    public bool canPause = true;
    public bool restarted;
    private bool isTransitioning;
    public PlayerInput playerInput;
    private InputAction pauseAction;
    private InputAction menuExitUI;
    public static PauseManager Instance;
    public Button resumeButton;
    public Animator resumeAnimator;
    public Button exitButton;
    public Animator exitAnimator;
    public Animator pauseAnimator;
    private EventManager eventManager;
    public AudioSource clickSFX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseAction = playerInput.actions.FindAction("Pause");
        menuExitUI = InputSystem.actions.FindAction("PauseExit");
        resumeButton.onClick.AddListener(ResumeGame);
        resumeAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
        exitButton.onClick.AddListener(ReturnToMenu);
        exitAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
        pauseAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
        eventManager = FindAnyObjectByType<EventManager>();
        isPaused = false;
    }
    //private void Awake()
    //{
    //    if (Instance == null)
    //    {
    //        Instance = this;
    //        DontDestroyOnLoad(gameObject);
    //    }
    //    else if (Instance != this)
    //    {
    //        Destroy(this.gameObject);
    //    }

    //}

    // Update is called once per frame
    void Update()
    {
        if (pauseAction.WasPressedThisFrame() && canPause || menuExitUI.WasPressedThisFrame() && canPause)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
        if(playerInput == null)
        {
            playerInput = FindAnyObjectByType<PlayerInput>();
        }
    }

    public void PauseGame()
    {
        clickSFX.Play();
        if (playerInput != null && playerInput.inputIsActive) playerInput.SwitchCurrentActionMap("UI");
        pauseAnimator.SetTrigger("pause");
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void ResumeGame()
    {
        clickSFX.Play();
        if (playerInput != null && playerInput.inputIsActive) playerInput.SwitchCurrentActionMap("Player");
        pauseAnimator.SetTrigger("unpause");
        Time.timeScale = 1f;
        isPaused = false;
    }
    public void ReturnToMenu()
    {
        StartCoroutine(ReturnToMenuActions());
    }
    public IEnumerator ReturnToMenuActions()
    {
        clickSFX.Play();
        eventManager.transitionAnimator.SetTrigger("fadeIn");
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene("MainMenu");
    }

    private void OnEnable()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Time.timeScale = 1f;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeForNewScene(scene);
        isPaused = false;
        canPause = true;
        playerInput.SwitchCurrentActionMap("Player");
    }
    private void InitializeForNewScene(Scene scene)
    {
        playerInput = FindAnyObjectByType<PlayerInput>();
    }
}
