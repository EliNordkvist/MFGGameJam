using System.Collections;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public Button playButton;
    public Animator screenFade;
    public Button exitButton;
    public AudioSource clickSFX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playButton.onClick.AddListener(PlayGame);
        exitButton.onClick.AddListener(ExitGame);
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlayGame()
    {
        StartCoroutine(PlayGameActions());
    }
    public IEnumerator PlayGameActions()
    {
        clickSFX.Play();
        screenFade.SetTrigger("fadeOut");
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitGame()
    {
        StartCoroutine (ExitGameActions());
    }
    public IEnumerator ExitGameActions()
    {
        clickSFX.Play();
        screenFade.SetTrigger("fadeOut");
        yield return new WaitForSeconds (3);
        Application.Quit();
    }
}
