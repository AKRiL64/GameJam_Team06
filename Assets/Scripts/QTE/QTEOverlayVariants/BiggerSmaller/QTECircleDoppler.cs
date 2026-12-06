using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QTECircleDoppler: QTECircle
{
    [SerializeField] private QTECircle dopplerCircle;
    [SerializeField] private Transform dopplerParent;
    [SerializeField] private Color originalColor = Color.darkGreen;
    [SerializeField] private Color dopplerColor = Color.darkRed;
    [SerializeField] private Color mediumColor = Color.darkOliveGreen;

    [SerializeField] private float colorTransitionDuration = 2f;

    private List<QTECircle> dopplers = new List<QTECircle>();
    private Coroutine colorChange;

    private bool isResetting = false;

    public override void SetNext()
    {
        base.SetNext();
        if (!isResetting)
            SpawnDopplers();
    }

    public override void ResetState()
    {
        isResetting = true;
        base.ResetState();
        isResetting = false;
        SpawnDopplers();
    }

    private void SpawnDopplers()
    {
        ClearDopplers();

        int dopplerCount = GetDopplerCount();

        List<QTECircle> circles = new();
        List<Color> targetColors = new();
        List<float> positions = new();
        
        SetFillColor(mediumColor);
        circles.Add(this);
        targetColors.Add(originalColor);
        positions.Add(CurrentPosition);

        float step = 360f / (dopplerCount + 1);
        for (int i = 0; i < dopplerCount; i++)
        {
            float newPosition = CurrentPosition + step * (i + 1);
            
            QTECircle newDoppler = Instantiate(dopplerCircle, dopplerParent, false);
            
            newDoppler.SetBackgroundVisible(false);
            newDoppler.SetFillColor(mediumColor);
            newDoppler.SetFillColor(mediumColor);
            dopplers.Add(newDoppler);
            circles.Add(newDoppler);
            targetColors.Add(dopplerColor);
            positions.Add(newPosition);
        }

        if (this.gameObject.activeInHierarchy) 
            colorChange = StartCoroutine(DecolorGradually(circles, targetColors, positions));
    }

    private int GetDopplerCount()
    {
        float fillPercentage = QTEAnticipationBar.FillPercentage;
        if (fillPercentage < 0.4f)
            return 1;
        if (fillPercentage < 0.6f)
            return 2;
        if (fillPercentage < 0.8f)
            return 3;
        return 4;
    }

    private IEnumerator DecolorGradually(List<QTECircle> circles, List<Color> targetColors, List<float> positions)
    {
        yield return null;
        
        for (int i = 0; i < circles.Count; i++)
        {
            circles[i].SetCircleSize(CurrentSize);
            circles[i].SetCirclePosition(positions[i]);
            circles[i].SetFillColor(mediumColor);
        }
        if (colorTransitionDuration <= 0f)
        {
            for (int i = 0; i < circles.Count; i++)
            {
                circles[i].SetFillColor(targetColors[i]);
            }

            yield break;
        }

        float timer = 0f;
        while (timer < colorTransitionDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / colorTransitionDuration);
            for (int i = 0; i < circles.Count; i++)
            {
                Color newColor = Color.Lerp(mediumColor, targetColors[i], progress);
                circles[i].SetFillColor(newColor);
            }

            yield return null;
        }

        for (int i = 0; i < circles.Count; i++)
        {
            circles[i].SetFillColor(targetColors[i]);
        }

        colorChange = null;
    }

    private void ClearDopplers()
    {
        if (colorChange != null)
        {
            StopCoroutine(colorChange);
            colorChange = null;
        }

        foreach (QTECircle doppler in dopplers)
        {
            if (doppler != null)
                Destroy(doppler.gameObject);
        }

        dopplers.Clear();
    }

    private void OnDestroy()
    {
        ClearDopplers();
    }
}
