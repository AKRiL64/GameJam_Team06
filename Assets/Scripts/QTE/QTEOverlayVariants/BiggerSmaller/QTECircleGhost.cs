using UnityEngine;

public class QTECircleGhost : QTECircle
{
    [SerializeField] private float moveSpeed = 90f;
    [SerializeField] private int moveDirection = 1;

    [SerializeField] private float fadeOutDuration = 1f;
    [SerializeField] private float invisibleDuration = 1f;
    [SerializeField] private float fadeInDuration = 1f;

    private float visibilityTimer;
    private float initialAlpha;

    private void Awake()
    {
        base.Awake();
        initialAlpha = circleFillImage.color.a;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!isActive)
            return;

        float deltaTime = Time.fixedDeltaTime;
        SetCirclePosition(CurrentPosition + moveDirection * moveSpeed * deltaTime);

        float cycleDuration = fadeOutDuration + invisibleDuration + fadeInDuration;
        if (cycleDuration <= 0f)
            return;
        visibilityTimer = (visibilityTimer + deltaTime) % cycleDuration;

        float alpha;
        if (visibilityTimer < fadeOutDuration)
        {
            alpha = 1f - visibilityTimer / fadeOutDuration;
        }
        else if (visibilityTimer < fadeOutDuration + invisibleDuration)
        {
            alpha = 0f;
        }
        else
        {
            float fadeInTimer = visibilityTimer - fadeOutDuration - invisibleDuration;
            alpha = fadeInTimer / fadeInDuration;
        }

        SetFillAlpha(alpha);
    }

    private void SetFillAlpha(float mult)
    {
        Color color = circleFillImage.color;
        color.a = initialAlpha * mult;
        circleFillImage.color = color;
    }

    public override void ResetState()
    {
        base.ResetState();
        visibilityTimer = 0f;
        SetFillAlpha(1f);
    }
    
    public override void SetNext()
    {
        base.SetNext();
        visibilityTimer = 0f;
        SetFillAlpha(1f);
    }
}
