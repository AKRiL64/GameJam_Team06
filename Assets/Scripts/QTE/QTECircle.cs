
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class QTECircle : MonoBehaviour
{
    public Action NegativeCondition;

    [SerializeField] private Image circleImage;
    [SerializeField] protected Image circleFillImage;
    [SerializeField] private QTEAngleRespawnStrategy angleRespawnStrategy = QTEAngleRespawnStrategy.Random;
    [SerializeField] private QTESizeRespawnStrategy sizeRespawnStrategy = QTESizeRespawnStrategy.Constant;

    [Header("Scale Animation")]
    [SerializeField] private float scaleMultiplier = 1.15f;
    [SerializeField] private float scaleDuration = 0.15f;

    [SerializeField] private float minSize = 10f;
    public float MinSize => minSize;
    [SerializeField] private float maxSize = 30f;
    public float MaxSize => maxSize;
    [SerializeField] private float startSize = 20f;
    public float StartSize => startSize;

    protected float currentPosition;
    public float CurrentPosition => currentPosition;
    private float currentSize;
    public float CurrentSize => currentSize;

    protected bool isActive = false;

    private Vector3 originalScale;
    private Coroutine scaleCoroutine;

    public Vector2 CurrentBounds
        => new Vector2(circleFillImage.transform.eulerAngles.z,
        circleFillImage.transform.eulerAngles.z + currentSize);

    public bool AngleWithinBounds(float angleInDegrees)
        => (angleInDegrees >= CurrentBounds.x && angleInDegrees <= CurrentBounds.y)
           || ((angleInDegrees + 360) >= CurrentBounds.x && (angleInDegrees + 360) <= CurrentBounds.y);

    protected virtual void Awake()
    {
        originalScale = transform.localScale;
    }

    private void Start()
    {
        ResetState();
    }

    public void PlayScaleAnimation()
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);

        scaleCoroutine = StartCoroutine(ScaleAnimation());
    }

    private IEnumerator ScaleAnimation()
    {
        float elapsed = 0f;

        while (elapsed < scaleDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / scaleDuration);
            float scale = Mathf.Lerp(scaleMultiplier, 1f, t);

            transform.localScale = originalScale * scale;

            yield return null;
        }

        transform.localScale = originalScale;
        scaleCoroutine = null;
    }

    public virtual void SetNext()
    {
        float newAngle = QTECircleRespawnStrategySupplier.GetRespawnAngle(angleRespawnStrategy, this);
        float newSize = QTECircleRespawnStrategySupplier.GetRespawnSize(sizeRespawnStrategy, this);
        SetCircleSize(newSize);
        SetCirclePosition(newAngle);
    }

    protected virtual void FixedUpdate()
    {
        if (!isActive)
            return;
    }

    public void SetCircleSize(float sizeInDegrees)
    {
        currentSize = sizeInDegrees;
        circleFillImage.fillAmount = currentSize / 360f;
    }

    public void SetCirclePosition(float positionInDegrees)
    {
        currentPosition = Mathf.Repeat(positionInDegrees, 360f);

        circleFillImage.transform.rotation = Quaternion.Euler(
            0, 0,
            currentPosition - GetOffsetInDegrees()
        );
    }

    private float GetOffsetInDegrees()
    {
        float sizeOfFill = circleFillImage.fillAmount;
        return sizeOfFill * 360f / 2;
    }

    public virtual void ResetState()
    {
        SetNext();
        currentSize = startSize;
        SetCircleSize(currentSize);
        SetCirclePosition(0f);
        //isActive = false;
    }

    public void Activate()
    {
        isActive = true;
    }

    public void SetFillColor(Color color)
    {
        circleFillImage.color = color;
    }

    public void SetBackgroundVisible(bool visible)
    {
        circleImage.enabled = visible;
    }
}
