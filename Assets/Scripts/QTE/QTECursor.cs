using System;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UI;

public class QTECursor: MonoBehaviour
{
    [SerializeField] private GameObject cursorObject;
    
    [SerializeField] private float initialRotationSpeedDegreePerSecond = 180f;
    [SerializeField] private RotationDirection rotationDirection = RotationDirection.Clockwise;
    [SerializeField] private QTEDirectionRespawnStrategy directionRespawnStrategy = QTEDirectionRespawnStrategy.Constant;
    [SerializeField] private QTESpeedRespawnStrategy speedRespawnStrategy = QTESpeedRespawnStrategy.Constant;
    [SerializeField] private QTECursorPositionRespawnStrategy  positionRespawnStrategy = QTECursorPositionRespawnStrategy.Constant;
    [SerializeField] private float speedMofificatorMofifier = 0.7f;
    public RotationDirection RotationDirection => rotationDirection;
    
    [SerializeField] private float minRotationSpeed = 120f;
    public float MinRotationSpeed => minRotationSpeed;
    [SerializeField] private float maxRotationSpeed = 270f;
    public float MaxRotationSpeed => maxRotationSpeed;
    private float rotationSpeed;
    public float RotationSpeed => rotationSpeed;
    
    private bool canRotate = false;

    public float CurrentRotation => cursorObject.transform.eulerAngles.z;
    
    private int RotationDirectionInt => rotationDirection == RotationDirection.Clockwise ? -1 : 1;
    

    private void Awake()
    {
        ResetState();
    }

    private void FixedUpdate()
    {
        if (canRotate)
        {
            SetPosition(CurrentRotation);
        }
    }

    private void SetPosition(float angle)
    {
        cursorObject.transform.rotation = Quaternion.Euler(
            0, 0,
            angle + RotationDirectionInt * rotationSpeed * Time.fixedDeltaTime
        );
    }
    
    public void SetNext()
    {
        RotationDirection newDirection = QTECursorRespawnStrategySupplier.GetRespawnDirection(
            directionRespawnStrategy, this);
        float newSpeed = QTECursorRespawnStrategySupplier.GetRespawnSpeed(
            speedRespawnStrategy, this);
        float newPosition = QTECursorRespawnStrategySupplier.GetRespawnPosition(
            positionRespawnStrategy, this);
        SetPosition(newPosition);
        rotationDirection = newDirection;
        rotationSpeed = newSpeed;
    }

    public void ResetState()
    {
        canRotate = false;
        SetNext();
        rotationSpeed = initialRotationSpeedDegreePerSecond;
        rotationDirection = RotationDirection.Clockwise;
        SetPosition(0f);
    }

    public void StartMoving()
    {
        canRotate = true;
    }
}
