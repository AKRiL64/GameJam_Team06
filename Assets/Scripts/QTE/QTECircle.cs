using UnityEngine;
using UnityEngine.UI;

public class QTECircle : MonoBehaviour
{
    [SerializeField] private Image circleImage;
    [SerializeField] private Image circleFillImage;
    [SerializeField] private QTEAngleRespawnStrategy angleRespawnStrategy = QTEAngleRespawnStrategy.Random;
    [SerializeField] private QTESizeRespawnStrategy sizeRespawnStrategy = QTESizeRespawnStrategy.Constant;

    [SerializeField] private float minSize = 10f;
    public float MinSize => minSize;
    [SerializeField] private float maxSize = 30f;
    public float MaxSize => maxSize;
    [SerializeField] private float startSize = 20f;

    private float currentSize;
    public float CurrentSize => currentSize;
    
    public Vector2 CurrentBounds 
        => new Vector2(circleFillImage.transform.eulerAngles.z,
        circleFillImage.transform.eulerAngles.z + currentSize);
    public bool AngleWithinBounds(float angleInDegrees) 
        => (angleInDegrees >= CurrentBounds.x && angleInDegrees <= CurrentBounds.y) 
           || ((angleInDegrees + 360) >= CurrentBounds.x && (angleInDegrees + 360) <= CurrentBounds.y);

    private void Start()
    {
        ResetState();
    }
    
    public void SetNext()
    {
        float newAngle = QTECircleRespawnStrategySupplier.GetRespawnAngle(angleRespawnStrategy, this);
        float newSize = QTECircleRespawnStrategySupplier.GetRespawnSize(sizeRespawnStrategy,this);
        SetCircleSize(newSize);
        SetCirclePosition(newAngle);
    }
    
    public void SetCircleSize(float sizeInDegrees)
    {
        currentSize = sizeInDegrees;
        circleFillImage.fillAmount = currentSize/360f;
    }

    public void SetCirclePosition(float positionInDegrees)
    {
        circleFillImage.transform.rotation = Quaternion.Euler(0, 0,
            positionInDegrees - GetOffsetInDegrees());
    }

    private float GetOffsetInDegrees()
    {
        float sizeOfFill = circleFillImage.fillAmount;
        return sizeOfFill * 360f / 2;
    }

    public void ResetState()
    {
        
        SetNext();
        currentSize = startSize;
        SetCircleSize(currentSize);
        SetCirclePosition(0f);
    }
}
