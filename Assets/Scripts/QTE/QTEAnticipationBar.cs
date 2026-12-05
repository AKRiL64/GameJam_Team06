using UnityEngine;
using UnityEngine.UI;

public class QTEAnticipationBar: MonoBehaviour
{
    [SerializeField] private Image fillBar;
    
    private float currentAnticipation;
    private float maxAnticipation;
    
    public void SetFill(float fillAmount)
    {
        fillBar.fillAmount = fillAmount;
    }

    public void PositiveAnticipation()
    {
        
    }

    public void NegativeAnticipation()
    {
        
    }
    
    
}
