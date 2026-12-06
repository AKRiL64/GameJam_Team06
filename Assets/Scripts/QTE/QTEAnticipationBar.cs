using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class QTEAnticipationBar : MonoBehaviour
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

    [Header("Combo Speed")]
    [SerializeField] private QTEOverlay qteOverlay;
    [SerializeField] private float maxComboSpeedMultiplier = 2f;
    [SerializeField] private int comboForMaxSpeed = 10;

    [Header("Positive Shake")]
    [SerializeField] private float positiveShakeDuration = 0.15f;
    [SerializeField] private float positiveShakeMagnitude = 5f;

    [Header("Negative Shake")]
    [SerializeField] private float negativeShakeDuration = 0.15f;
    [SerializeField] private float negativeShakeMagnitude = 5f;

    public event Action OnAnticipationFull;
    public event Action OnAnticipationEmpty;

    private float currentAnticipation;
    private bool isActive = false;

    private RectTransform fillBarTransform;
    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    private void Start()
    {
        currentAnticipation = startingAnticipation;

        fillBarTransform = fillBar.rectTransform;
        originalPosition = fillBarTransform.localPosition;

        AnticipationUpdated();
    }

    public void SetFill(float fillAmount)
    {
        fillBar.fillAmount = fillAmount;
    }

    public void PositiveAnticipation()
    {
        float comboProgress = 0f;

        if (qteOverlay != null)
        {
            comboProgress = Mathf.Clamp01(
                (float)qteOverlay.CurrentCombo / Mathf.Max(1, comboForMaxSpeed)
            );
        }

        float multiplier = Mathf.Lerp(
            1f,
            maxComboSpeedMultiplier,
            comboProgress
        );

        currentAnticipation += positiveAmount * multiplier;
        AnticipationUpdated();

        StartShake(positiveShakeDuration, positiveShakeMagnitude);
    }

    public void NegativeAnticipation()
    {
        currentAnticipation -= negativeAmount;
        AnticipationUpdated();

        StartShake(negativeShakeDuration, negativeShakeMagnitude);
    }

    private void StartShake(float duration, float magnitude)
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(Shake(duration, magnitude));
    }

    private IEnumerator Shake(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            Vector2 randomOffset =
                UnityEngine.Random.insideUnitCircle * magnitude;

            fillBarTransform.localPosition =
                originalPosition + (Vector3)randomOffset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        fillBarTransform.localPosition = originalPosition;
        shakeCoroutine = null;
    }

    private void AnticipationUpdated()
    {
        Debug.Log(currentAnticipation);

        fillBar.fillAmount = Mathf.Clamp(
            currentAnticipation / maxAnticipation,
            0f,
            1f
        );

        fillModifierNum = fillBar.fillAmount;

        if (currentAnticipation <= 0f)
            OnAnticipationEmpty?.Invoke();
        else if (currentAnticipation >= maxAnticipation)
            OnAnticipationFull?.Invoke();
    }

    public void ResetState()
    {
        currentAnticipation = startingAnticipation;
        //StopAnticipation();

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }

        if (fillBarTransform != null)
            fillBarTransform.localPosition = originalPosition;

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
        if (!isActive)
            return;

        currentAnticipation -= decreaseSpeed * Time.fixedDeltaTime;

        AnticipationUpdated();
    }
}