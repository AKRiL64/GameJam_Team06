using UnityEngine;

public static class QTECursorRespawnStrategySupplier
{
    public static float GetRespawnSpeed(QTESpeedRespawnStrategy strategy, QTECursor cursor)
    {
        switch (strategy)
        {
            case QTESpeedRespawnStrategy.Constant:
                return cursor.RotationSpeed;
            case QTESpeedRespawnStrategy.Random:
                return Random.Range(cursor.MinRotationSpeed, cursor.MaxRotationSpeed);
            default:
                break;
        }
        return 0f;
    }

    public static RotationDirection GetRespawnDirection(QTEDirectionRespawnStrategy strategy, QTECursor cursor)
    {
        switch (strategy)
        {
            case QTEDirectionRespawnStrategy.Constant:
                return cursor.RotationDirection;
            case QTEDirectionRespawnStrategy.Opposite:
                if (cursor.RotationDirection == RotationDirection.Clockwise)
                {
                    return RotationDirection.CounterClockwise;
                }
                else
                {
                    return RotationDirection.Clockwise;
                }
            case QTEDirectionRespawnStrategy.Random:
                int chosenDirection = Random.Range(0, 1);
                if (cursor.RotationDirection == RotationDirection.Clockwise)
                {
                    return RotationDirection.CounterClockwise;
                }
                else
                {
                    return RotationDirection.Clockwise;
                }
            default:
                break;
        }
        return RotationDirection.Clockwise;
    }

    public static float GetRespawnPosition(QTECursorPositionRespawnStrategy strategy, QTECursor cursor)
    {
        switch (strategy)
        {
            case QTECursorPositionRespawnStrategy.Constant:
                return cursor.CurrentRotation;
            case QTECursorPositionRespawnStrategy.Opposite:
                return (cursor.CurrentRotation + 180)%360f;
            case QTECursorPositionRespawnStrategy.Random:
                return Random.Range(0, 359);
            default:
                return 0f;
        }
    }
}
