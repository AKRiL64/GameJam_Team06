using System;
using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

public class QTEOverlay : MonoBehaviour
{
    [SerializeField] private QTECircle circle;
    [SerializeField] private QTEAnticipationBar anticipationBar;
    [SerializeField] private QTECursor cursor;
    [SerializeField] private EventReference winSound;
    [SerializeField] private EventReference loseSound;
    [SerializeField] private EventReference correctSound;
    [SerializeField] private EventReference incorrectSound;

    [SerializeField] private GameObject pauseText;
    public QTEReactions reactions;

    public event Action OnLose;
    public event Action OnWin;

    private void Start()
    {
        if(reactions == null){
        reactions =GetComponentInParent<QTEReactions>();}

        if (reactions == null)
        {
            Debug.LogError("QTEReactions was not found on overlay", this); //remove later
        }
        ResetState();
        Pause();
        anticipationBar.OnAnticipationEmpty += Lose;
        anticipationBar.OnAnticipationFull += Win;
    }

    public void ShowMenu()
    {
        ResetState();
        Pause();
    }

    private void HideMenu()
    {
        this.gameObject.SetActive(false);
    }

    private void Unpause()
    {
        QTEInputListener.Instance.QteUnpause -= Unpause;
        StartQTE();
        pauseText.SetActive(false);
        circle.Activate();
    }

    private void Pause()
    {
        ResetState();
        pauseText.SetActive(true);
        QTEInputListener.Instance.QteUnpause += Unpause;
    }

    public void StartQTE()
    {
        QTEInputListener.Instance.QteConfirm += OnConfirmAction;
        circle.NegativeCondition += anticipationBar.NegativeAnticipation;
        cursor.StartMoving();
        anticipationBar.StartAnticipation();
    }

    private void EndQTE()
    {
        QTEInputListener.Instance.QteConfirm -= OnConfirmAction;
        circle.NegativeCondition -= anticipationBar.NegativeAnticipation;
    }

    private void OnConfirmAction()
    {
        if (circle.AngleWithinBounds(cursor.CurrentRotation))
        {
            if (reactions != null)
            {
                reactions.ShowHit();
            }

            anticipationBar.PositiveAnticipation();
            RuntimeManager.PlayOneShot(correctSound);
        }
        else
        {
            if (reactions != null)
            {
                reactions.ShowMiss();
            }

            anticipationBar.NegativeAnticipation();
            RuntimeManager.PlayOneShot(incorrectSound);
        }

        circle.SetNext();
        cursor.SetNext();
        cursor.OnClicked();
    }

    private void ResetState()
    {
        anticipationBar.ResetState();
        circle.ResetState();
        cursor.ResetState();
    }

    private void Lose()
    {
        RuntimeManager.PlayOneShot(loseSound);
        OnLose?.Invoke();
        ResetState();
        EndQTE();
        Debug.Log("Lose");
        HideMenu();
    }

    private void Win()
    {
        RuntimeManager.PlayOneShot(winSound);
        OnWin?.Invoke();
        ResetState();
        EndQTE();
        Debug.Log("Win");
        HideMenu();
    }
}