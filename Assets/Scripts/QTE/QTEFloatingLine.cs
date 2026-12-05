using System.Collections;
using TMPro;
using UnityEngine;

public class QTEFloatingLine : MonoBehaviour
{
    public TMP_Text lineText;
    public CanvasGroup lineOpacity;

    public void PlayLine(string spokenLine, bool spokenByPlayer)
    {
        RectTransform subtitleRect = (RectTransform)transform;
        Vector2 speakerAnchor;
        if (spokenByPlayer) {
            subtitleRect.anchorMin =  new Vector2(1f, 0.65f);
            subtitleRect.anchorMax =  new Vector2(1f, 0.65f);
            subtitleRect.pivot =  new Vector2(1f,0.5f);
            subtitleRect.anchoredPosition =  new Vector2(-24f,0f);
            lineText.alignment = TextAlignmentOptions.MidlineRight;
        }
        else
        {
            subtitleRect.anchorMin =  new Vector2(0f, 0.65f);
            subtitleRect.anchorMax =  new Vector2(0f, 0.65f);
            subtitleRect.pivot =  new Vector2(0f,0.5f);
            subtitleRect.anchoredPosition =  new Vector2(24f,0f);
            lineText.alignment = TextAlignmentOptions.MidlineLeft;
        }
        subtitleRect.sizeDelta = new Vector2(180f, 100f);
        lineText.text = spokenLine;
        lineOpacity.alpha = 0f;
        StartCoroutine(FadeAndFall(subtitleRect));
    }

    private IEnumerator FadeAndFall(RectTransform subtitleRect)
    {
        float secondsSinceFadeStarted = 0f;
        float fadeInDuration = 0.3f;
        float fallDuration = 0.7f;
        float fadeOutStart = fadeInDuration + 4f;
        float totalDuration = fadeOutStart + fallDuration;
        Vector2 startPosition = subtitleRect.anchoredPosition;
        Vector2 endPosition = startPosition + new Vector2(0f, -120f);
        while (secondsSinceFadeStarted < fadeOutStart)
        {secondsSinceFadeStarted += Time.deltaTime;
        float visibility = secondsSinceFadeStarted/fadeInDuration;
        lineOpacity.alpha = Mathf.Lerp(0f,1f,visibility);
        subtitleRect.anchoredPosition = Vector2.Lerp(startPosition,endPosition,secondsSinceFadeStarted/totalDuration);
        yield return null;
        }
        float secondsSinceFallStarted = secondsSinceFadeStarted - fadeOutStart;
        while (secondsSinceFallStarted < fallDuration) {
            secondsSinceFallStarted+= Time.deltaTime;
            float fallProgress = secondsSinceFallStarted /fallDuration;
            subtitleRect.anchoredPosition =Vector2.Lerp(startPosition, endPosition,(fadeOutStart + secondsSinceFadeStarted)/totalDuration);
            lineOpacity.alpha = Mathf.Lerp(1f,0f,fallProgress);
            yield return null;
        }

        Destroy(gameObject);
    }
}