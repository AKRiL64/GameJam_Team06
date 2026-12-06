using UnityEngine;

public class QTECircleBiggerSmaller: QTECircle
{
    //it should resize for 7 full seconds from one edge condition to another, so that makes 3.5 seconds
    //from 0 to 70 that makes 10 degree per sec
    //IMPORTANT: make it 0 -> 35 -> 70 in inspector
    [SerializeField] private bool isGrowing = true;
    [SerializeField] private float resizeSpeed = 10f;
    [SerializeField] private float moveSpeed = 90f;
    [SerializeField] private int moveDirection = 1;
    
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (!isActive)
            return;
        
        float newSize = CurrentSize + (isGrowing ? 1 : -1) * resizeSpeed * Time.fixedDeltaTime;
        float newPosition = CurrentPosition + moveDirection * moveSpeed * Time.fixedDeltaTime;
        
        SetCircleSize(newSize);
        SetCirclePosition(newPosition);

        if (newSize > MaxSize || newSize <= 0)
        {
            NegativeCondition?.Invoke();
            SetNext();
        } 
    }

    public override void SetNext()
    {
        base.SetNext();
        if (CurrentSize > MaxSize || CurrentSize <= 0)
            SetCircleSize(StartSize);
        moveDirection = -moveDirection;
        isGrowing = !isGrowing;
    }

    public override void ResetState()
    {
        base.ResetState();
        moveDirection = 1;
        isGrowing = true;
        isActive = false;
    }
}
