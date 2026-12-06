
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITrail : MonoBehaviour
{
    [SerializeField] private RectTransform target;
    [SerializeField] private Image trailPrefab;
    [SerializeField] private RectTransform trailParent;

    [SerializeField] private int trailCount = 5;
    [SerializeField] private float spacing = 0.05f;
    [SerializeField] private float sizeMultiplier = 0.6f;

    private readonly List<Image> trailImages = new List<Image>();
    private readonly List<Vector3> positionHistory = new List<Vector3>();
    private readonly List<Quaternion> rotationHistory = new List<Quaternion>();

    private Vector2 originalSize;

    private void Start()
    {
        originalSize = trailPrefab.rectTransform.sizeDelta;

        for (int i = 0; i < trailCount; i++)
        {
            Image image = Instantiate(trailPrefab, trailParent);
            image.raycastTarget = false;
            trailImages.Add(image);
        }

        for (int i = 0; i < 200; i++)
        {
            positionHistory.Add(target.position);
            rotationHistory.Add(target.rotation);
        }
    }

    private void FixedUpdate()
    {
        positionHistory.Insert(0, target.position);
        rotationHistory.Insert(0, target.rotation);

        if (positionHistory.Count > 200)
        {
            positionHistory.RemoveAt(200);
            rotationHistory.RemoveAt(200);
        }

        for (int i = 0; i < trailCount; i++)
        {
            int historyIndex = Mathf.Clamp(
                Mathf.RoundToInt((i + 1) * spacing * 100f),
                0,
                positionHistory.Count - 1
            );

            RectTransform rect = trailImages[i].rectTransform;

            rect.position = positionHistory[historyIndex];
            rect.rotation = rotationHistory[historyIndex];

            float t = ((float)(i + 1) / trailCount);

            rect.sizeDelta = originalSize *
                Mathf.Lerp(1f, sizeMultiplier, t);

            Color color = trailImages[i].color;
            color.a = (1f - t) * 0.7f;
            trailImages[i].color = color;
        }
    }
}
