using UnityEngine;
using UnityEngine.UI;

public class QTEOverlay : MonoBehaviour
{
    [SerializeField] private QTECircle circle;
    [SerializeField] private QTEAnticipationBar anticipationBar;
    [SerializeField] private QTECursor cursor;

    private void Start()
    {
        ResetState();
        Pause();
    }

    private void Unpause()
    {
        Debug.Log("QTE UNPAUSED");

        QTEInputListener.Instance.QteUnpause -= Unpause;
        StartQTE();
        
    }

    private void Pause()
    {
        ResetState();
        QTEInputListener.Instance.QteUnpause += Unpause;
    }
    
    public void StartQTE()
    {
        QTEInputListener.Instance.QteConfirm += OnConfirmAction;
        cursor.StartMoving();
    }

    private void EndQTE()
    {
        QTEInputListener.Instance.QteConfirm -= OnConfirmAction;
    }

    private void OnConfirmAction()
    {
        if (circle.AngleWithinBounds(cursor.CurrentRotation))
        {
            circle.SetNext();
            cursor.SetNext();
        }
    }

    private void ResetState()
    {
        anticipationBar.SetFill(0.0f);
        circle.ResetState();
        cursor.ResetState();
    }
    
}
