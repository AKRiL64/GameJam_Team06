using FMOD.Studio;
using FMODUnity;
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinController : MonoBehaviour
{
    [SerializeField] private int maxWins = 3;
    [SerializeField] private TMP_Text winText;
    [SerializeField] List<GameObject> games;
    [SerializeField] Animator anim;
    [SerializeField] EventReference music;
    EventInstance musicInstance;
    public int winCount;

    private void Start()
    {
        UpdateWinText();
        musicInstance = RuntimeManager.CreateInstance(music);
        musicInstance.start();
    }

    public void AddWin()
    {
        if (winCount >= maxWins)
            return;

        winCount++;
        UpdateWinText();
        anim.SetTrigger("yay");
    }

    private void UpdateWinText()
    {
        winText.text = $"{winCount}/{maxWins} convinced";
    }

    public bool AllWinsCompleted()
    {
        return winCount >= maxWins;
    }

    public void NextGame()
    {
        games[winCount-1].SetActive(false);
        games[winCount].SetActive(true);
    }
    public void WinGame()
    {
        musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicInstance.release();
        SceneManager.LoadScene("MainScene2");
    }
}