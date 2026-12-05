using UnityEngine;
using UnityEngine.UI;

public class QTEAnticipationBar: MonoBehaviour
{
    [SerializeField] private Image fillBar;
    
    public void SetFill(float fillAmount)
    {
        fillBar.fillAmount = fillAmount;
    }
    
    
}
