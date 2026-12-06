using System;
using UnityEngine;
using UnityEngine.UI;

public class QTEAnticipationBar: MonoBehaviour
{
    private static float fillModifierNum = 0;
    public static float FillModifier => 1 + fillModifierNum;
    public static float FillPercentage => fillModifierNum;
    
    [SerializeField] private Image fillBar;
    [SerializeField] private float positiveAmount = 5f;
    [SerializeField] private float negativeAmount = 5f;
    [SerializeField] private float decreaseSpeed = 0f;
    [SerializeField] private float startingAnticipation = 50f;
    [SerializeField] private float maxAnticipation = 100f;

    public event Action OnAnticipationFull;
    public event Action OnAnticipationEmpty;
    
    private float currentAnticipation;
    
    private bool isActive = false;

    private void Start()
    {
        currentAnticipation = startingAnticipation;
    }
    
    public void SetFill(float fillAmount)
    {
        fillBar.fillAmount = fillAmount;
    }

    public void PositiveAnticipation()
    {
        currentAnticipation += positiveAmount;
        AnticipationUpdated();
    }

    public void NegativeAnticipation()
    {
        currentAnticipation -= negativeAmount;
        AnticipationUpdated();
    }

    private void AnticipationUpdated()
    {
        Debug.Log(currentAnticipation);
        fillBar.fillAmount = Math.Clamp(currentAnticipation/maxAnticipation, 0f, 1f);
        fillModifierNum = fillBar.fillAmount;
        if (currentAnticipation <= 0f)
        {
            OnAnticipationEmpty?.Invoke();
        }
        else if  (currentAnticipation >= maxAnticipation)
        {
            OnAnticipationFull?.Invoke();
        }
    }

    public void ResetState()
    {
        currentAnticipation = startingAnticipation;
        StopAnticipation();
        AnticipationUpdated();
    }

    public void StartAnticipation()
    {
        isActive = true;
    }

    public void StopAnticipation()
    {
        isActive = false;
    }

    private void FixedUpdate()
    {
        if (isActive)
        {
            currentAnticipation -= decreaseSpeed*Time.fixedDeltaTime;
            AnticipationUpdated();
        }
    }
}
