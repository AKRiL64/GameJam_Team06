using UnityEngine;
using UnityEngine.UI;

public class QTEFillBar: MonoBehaviour
{
    [SerializeField] private Image fillBar;
    
    public void SetFill(float fillAmount)
    {
        fillBar.fillAmount = fillAmount;
    }
}
