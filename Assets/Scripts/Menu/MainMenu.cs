using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
public class MainMenu : MonoBehaviour
{
    public Image blackScreen;
    public string levelName ="PlayerInteactionTest"; 
    public GameObject howToPlayPanel;
    public GameObject creditsPanel;
    public bool startingGame;

    public void PlayGame()
    {
        if (startingGame)
        {
            return;
        }

        startingGame = true;
        StartCoroutine(DarkenAndLoad());
    }

    public void ShowHowToPlay()
    {
        howToPlayPanel.SetActive(true);
    }
    public void ShowCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        howToPlayPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    private IEnumerator DarkenAndLoad()
    {
        float fadeDuration = 1f;
        float fadeTime = 0f;
        blackScreen.color = new Color(0f,0f,0f,0f); 
        blackScreen.gameObject.SetActive(true);
        while (fadeTime < fadeDuration)
        {
            fadeTime += Time.deltaTime;
            float darkness = Mathf.Lerp(0f, 1f, fadeTime / fadeDuration);
            blackScreen.color = new Color(0f, 0f, 0f, darkness);
            yield return null;
        }

        SceneManager.LoadScene(levelName);
    }
}
