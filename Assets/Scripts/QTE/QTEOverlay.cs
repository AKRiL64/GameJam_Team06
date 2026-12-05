using UnityEngine;
using UnityEngine.UI;

public class QTEOverlay : MonoBehaviour
{
    [SerializeField] private QTECircle circle;
    [SerializeField] private QTEAnticipationBar anticipationBar;
    [SerializeField] private QTECursor cursor;


    private void Start()
    {
        QTEInputListener.Instance.QteConfirm += OnConfirmAction;
    }

    private void OnConfirmAction()
    {
        if (circle.AngleWithinBounds(cursor.CurrentRotation))
        {
            circle.SetNext();
            cursor.SetNext();
        }
    }
}
