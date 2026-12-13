using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EventManager : MonoBehaviour
{
    public GameObject[] enemies;
    private int unlockedEnemies = 1;
    private float enemySpawnRate = 5f;
    public int enemiesKilledTot = 0;
    public Transform[] spawnPoints;
    public bool isSpawning = true;
    public bool intermission;
    public bool intermissionPlayed = false;
    private SlotMachine slotMachine;
    public int points;
    public TextMeshProUGUI pointsText;
    public TextMeshProUGUI killsText;
    public Button againButton;
    public Button menuMutton;
    public Animator resultsAnimator;
    public Animator transitionAnimator;
    public PauseManager pauseManager;
    public Animator intermissionAnimator;
    public AudioSource clickSFX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(EnemySpawn());
        slotMachine = FindAnyObjectByType<SlotMachine>();
        againButton.onClick.AddListener(RestartGame);
        menuMutton.onClick.AddListener(ReturnToMenu);
        pauseManager = FindAnyObjectByType<PauseManager>();
        transitionAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    // Update is called once per frame
    void Update()
    {
        if(pauseManager == null)
        {
            pauseManager = FindAnyObjectByType<PauseManager>();
        }
        //intermissions
        //1
        if(enemiesKilledTot == 1 && !intermissionPlayed)
        {
            intermission = true;
            if(intermission)
            {
                slotMachine.canPressSlot = true;
                intermissionPlayed = true;
                IntermissionEvents();
            }
        }
        if(enemiesKilledTot == 2)
        {
            intermissionPlayed = false;
        }
        //2
        if (enemiesKilledTot == 5 && !intermissionPlayed)
        {
            intermission = true;
            if (intermission)
            {
                slotMachine.canPressSlot = true;
                intermissionPlayed = true;
                IntermissionEvents();
            }
        }
        if (enemiesKilledTot == 6)
        {
            intermissionPlayed = false;
        }
        //3
        if (enemiesKilledTot == 14 && !intermissionPlayed)
        {
            intermission = true;
            if (intermission)
            {
                unlockedEnemies = Mathf.Min(2, enemies.Length);
                slotMachine.canPressSlot = true;
                intermissionPlayed = true;
                IntermissionEvents();
            }
        }
        if (enemiesKilledTot == 15)
        {
            intermissionPlayed = false;
        }
        //4
        if (enemiesKilledTot == 22 && !intermissionPlayed)
        {
            intermission = true;
            if (intermission)
            {
                slotMachine.canPressSlot = true;
                intermissionPlayed = true;
                IntermissionEvents();
            }
        }
        if (enemiesKilledTot == 22)
        {
            intermissionPlayed = false;
        }
        //5
        if (enemiesKilledTot == 30 && !intermissionPlayed)
        {
            intermission = true;
            if (intermission)
            {
                slotMachine.canPressSlot = true;
                intermissionPlayed = true;
                IntermissionEvents();
            }
        }
        if (enemiesKilledTot == 31)
        {
            intermissionPlayed = false;
        }
    }
    private void IntermissionEvents()
    {
        intermissionAnimator.SetTrigger("intermission");
        enemySpawnRate = Mathf.Max(0.5f, enemySpawnRate - 1f);
        intermission = false;
        isSpawning = false;
    }
    public IEnumerator EnemySpawn()
    {
        while(isSpawning)
        {
            if (spawnPoints.Length > 0)
            {
                int randomIndex = Random.Range(0, spawnPoints.Length);
                int randomEnemy = Random.Range(0, unlockedEnemies);
                GameObject chosenEnemy = enemies[randomEnemy];
                Transform chosenSpawnPoint = spawnPoints[randomIndex];
                if(chosenEnemy != null)
                {
                    Instantiate(chosenEnemy, chosenSpawnPoint.transform.position, Quaternion.identity);
                }
                else
                {
                    Debug.Log("enemies null haha");
                }
                yield return new WaitForSeconds(enemySpawnRate);
            }
            else
            {
                yield return null;
            }
        }
    }

    public IEnumerator DeathStats()
    {
        pauseManager.canPause = false;
        pointsText.text += points;
        killsText.text += enemiesKilledTot;
        resultsAnimator.SetTrigger("results");
        yield return new WaitForSeconds(2f);
    }
    private IEnumerator RestartGameActions()
    {
        clickSFX.Play();
        pauseManager.canPause = false;
        transitionAnimator.SetTrigger("fadeIn");
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("SampleScene");
    }
    private void RestartGame()
    {
        StartCoroutine(RestartGameActions());
    }
    private void ReturnToMenu()
    {
        StartCoroutine(ReturnToMenuActions());
    }
    private IEnumerator ReturnToMenuActions()
    {
        clickSFX.Play();
        pauseManager.canPause = false;
        transitionAnimator.SetTrigger("fadeIn");
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("MainMenu");
    }
}
