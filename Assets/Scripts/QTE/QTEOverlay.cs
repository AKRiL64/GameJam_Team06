using UnityEngine;
using UnityEngine.UI;

public class QTEOverlay : MonoBehaviour
{
    [SerializeField] private QTECircle circle;
    [SerializeField] private QTEAnticipationBar anticipationBar;
    [SerializeField] private QTECursor cursor;

    [SerializeField] private GameObject pauseText;

    private void Start()
    {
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
            anticipationBar.PositiveAnticipation();
        }
        else
        {
            anticipationBar.NegativeAnticipation();
        }
        circle.SetNext();
        cursor.SetNext();
    }

    private void ResetState()
    {
        anticipationBar.ResetState();
        circle.ResetState();
        cursor.ResetState();
    }

    private void Lose()
    {
        ResetState();
        EndQTE();
        Debug.Log("Lose");
        HideMenu();
    }

    private void Win()
    {
        ResetState();
        EndQTE();
        Debug.Log("Win");
        HideMenu();
    }
    
}
