using UnityEngine;

public static class QTECircleRespawnStrategySupplier
{
    public static float GetRespawnAngle(QTEAngleRespawnStrategy strategy, QTECircle circle)
    {
        switch (strategy)
        {
            case QTEAngleRespawnStrategy.Random:
                return Random.Range(0f, 359f);
                break;
            default:
                Debug.LogWarning("Not specified behavior for such angle respawn strategy");
                break;
        }
        
        return 0f;
    }

    public static float GetRespawnSize(QTESizeRespawnStrategy strategy, QTECircle circle)
    {
        switch (strategy)
        {
            case QTESizeRespawnStrategy.Constant:
                return circle.CurrentSize;
                break;
            case QTESizeRespawnStrategy.Random:
                return Random.Range(circle.MinSize, circle.MaxSize);
            default:
                Debug.LogWarning("Not specified behavior for such size respawn strategy");
                break;
        }

        return 360f;
    }
}
