using System;
using System.Collections;
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public class ParticleSpawn
{
    public GameObject prefab;
    public Transform spawnPoint;
}

[System.Serializable]
public class ComboParticleSpawn
{
    public int comboSize;
    public ParticleSpawn[] particles;
}

public class QTEOverlay : MonoBehaviour
{
    [SerializeField] private QTECircle circle;
    [SerializeField] private QTEAnticipationBar anticipationBar;
    [SerializeField] private QTECursor cursor;
    [SerializeField] private UnityEvent winEvent;

    [Header("Sounds")]
    [SerializeField] private EventReference winSound;
    [SerializeField] private EventReference loseSound;
    [SerializeField] private EventReference correctSound;
    [SerializeField] private EventReference incorrectSound;

    [Header("Particles")]
    [SerializeField] private ParticleSpawn[] successParticles;
    [SerializeField] private ParticleSpawn[] unsuccessfulParticles;

    [Header("Combo")]
    [SerializeField] private TMP_Text comboCounter;
    [SerializeField] private ComboParticleSpawn[] comboParticles;

    [SerializeField] private float comboShakeDuration = 0.15f;
    [SerializeField] private float comboShakeMagnitude = 8f;

    [Header("Combo Scale")]
    [SerializeField] private float maxComboScale = 1.5f;
    [SerializeField] private int comboForMaxScale = 10;
    [SerializeField] private float scaleAnimationDuration = 0.15f;

    [Header("Combo Color")]
    [SerializeField] private Color minComboColor = Color.white;
    [SerializeField] private float colorAnimationDuration = 0.15f;

    [Header("Combo Timer")]
    [SerializeField] private Image comboTimerBar;
    [SerializeField] private float comboTime = 3f;

    private float currentComboTime;

    private int currentCombo = 0;
    private int maxCombo = 0;

    public int CurrentCombo => currentCombo;
    public int MaxCombo => maxCombo;

    public event Action<int> OnComboChanged;
    public event Action OnComboBroken;

    private RectTransform comboCounterTransform;
    private Vector3 comboCounterOriginalPosition;
    private Vector3 comboCounterOriginalScale;
    private Color comboCounterOriginalColor;

    private Coroutine comboShakeCoroutine;
    private Coroutine scaleCoroutine;
    private Coroutine colorCoroutine;

    [SerializeField] private GameObject pauseText;

    public QTEReactions reactions;

    public event Action OnLose;
    public event Action OnWin;

    [Header("Wrong Input Shake")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 8f;

    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        originalPosition = transform.localPosition;

        if (comboCounter != null)
        {
            comboCounterTransform = comboCounter.rectTransform;
            comboCounterOriginalPosition = comboCounterTransform.localPosition;
            comboCounterOriginalScale = comboCounterTransform.localScale;
            comboCounterOriginalColor = comboCounter.color;

            comboCounter.enabled = false;
        }

        if (comboTimerBar != null)
            comboTimerBar.fillAmount = 0f;
    }

    private void Update()
    {
        if (currentCombo <= 0)
            return;

        currentComboTime -= Time.deltaTime;

        if (comboTimerBar != null)
        {
            comboTimerBar.fillAmount =
                Mathf.Clamp01(currentComboTime / comboTime);
        }

        if (currentComboTime <= 0f)
            ResetCombo();
    }

    private void ShakeOverlay()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(Shake());
    }

    private IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * shakeMagnitude;
            transform.localPosition = originalPosition + (Vector3)offset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }

    private void ShakeComboCounter()
    {
        if (comboShakeCoroutine != null)
            StopCoroutine(comboShakeCoroutine);

        comboShakeCoroutine = StartCoroutine(ShakeCombo());
    }

    private IEnumerator ShakeCombo()
    {
        float elapsed = 0f;

        while (elapsed < comboShakeDuration)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * comboShakeMagnitude;

            comboCounterTransform.localPosition =
                comboCounterOriginalPosition + (Vector3)offset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        comboCounterTransform.localPosition = comboCounterOriginalPosition;
        comboShakeCoroutine = null;
    }

    private void UpdateComboScale()
    {
        if (comboCounterTransform == null)
            return;

        float progress = Mathf.Clamp01(
            (float)currentCombo / Mathf.Max(1, comboForMaxScale)
        );

        float scale = Mathf.Lerp(1f, maxComboScale, progress);

        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);

        scaleCoroutine = StartCoroutine(AnimateComboScale(scale));
    }

    private IEnumerator AnimateComboScale(float targetScale)
    {
        Vector3 startScale = comboCounterTransform.localScale;
        Vector3 endScale = comboCounterOriginalScale * targetScale;

        float elapsed = 0f;

        while (elapsed < scaleAnimationDuration)
        {
            float t = elapsed / scaleAnimationDuration;

            comboCounterTransform.localScale =
                Vector3.Lerp(startScale, endScale, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        comboCounterTransform.localScale = endScale;
        scaleCoroutine = null;
    }

    private void UpdateComboColor()
    {
        float progress = Mathf.Clamp01(
            (float)currentCombo / Mathf.Max(1, comboForMaxScale)
        );

        Color targetColor = Color.Lerp(
            minComboColor,
            comboCounterOriginalColor,
            progress
        );

        if (colorCoroutine != null)
            StopCoroutine(colorCoroutine);

        colorCoroutine = StartCoroutine(AnimateComboColor(targetColor));
    }

    private IEnumerator AnimateComboColor(Color targetColor)
    {
        Color startColor = comboCounter.color;
        float elapsed = 0f;

        while (elapsed < colorAnimationDuration)
        {
            float t = elapsed / colorAnimationDuration;

            comboCounter.color = Color.Lerp(startColor, targetColor, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        comboCounter.color = targetColor;
        colorCoroutine = null;
    }

    private void Start()
    {
        if (reactions == null)
            reactions = GetComponentInParent<QTEReactions>();

        if (reactions == null)
            Debug.LogError("QTEReactions was not found on overlay", this);

        ResetState();
        Pause();

        anticipationBar.OnAnticipationEmpty += Lose;
        anticipationBar.OnAnticipationFull += Win;
    }

    public void ShowMenu()
    {
        ResetState();
        Pause();
    }

    private void HideMenu()
    {
        gameObject.SetActive(false);
    }

    private void Unpause()
    {
        QTEInputListener.Instance.QteUnpause -= Unpause;
        StartQTE();
        pauseText.SetActive(false);
        circle.Activate();
    }

    private void Pause()
    {
        ResetState();
        pauseText.SetActive(true);
        QTEInputListener.Instance.QteUnpause += Unpause;
    }

    public void StartQTE()
    {
        QTEInputListener.Instance.QteConfirm += OnConfirmAction;
        circle.NegativeCondition += anticipationBar.NegativeAnticipation;
        cursor.StartMoving();
        anticipationBar.StartAnticipation();
    }

    private void EndQTE()
    {
        QTEInputListener.Instance.QteConfirm -= OnConfirmAction;
        circle.NegativeCondition -= anticipationBar.NegativeAnticipation;
    }

    private void SpawnParticles(ParticleSpawn[] particles)
    {
        foreach (ParticleSpawn particle in particles)
        {
            if (particle.prefab == null || particle.spawnPoint == null)
                continue;

            Instantiate(
                particle.prefab,
                particle.spawnPoint.position,
                particle.spawnPoint.rotation
            );
        }
    }

    private void UpdateCombo()
    {
        currentCombo++;

        if (currentCombo > maxCombo)
            maxCombo = currentCombo;

        // Refresh combo timer.
        currentComboTime = comboTime;

        if (comboTimerBar != null)
            comboTimerBar.fillAmount = 1f;

        if (comboCounter != null)
        {
            comboCounter.enabled = true;
            comboCounter.text = currentCombo.ToString();

            ShakeComboCounter();
            UpdateComboScale();
            UpdateComboColor();
        }

        OnComboChanged?.Invoke(currentCombo);

        foreach (ComboParticleSpawn comboParticle in comboParticles)
        {
            if (comboParticle.comboSize == currentCombo)
                SpawnParticles(comboParticle.particles);
        }
    }

    private void ResetCombo()
    {
        if (currentCombo > 0)
            OnComboBroken?.Invoke();

        currentCombo = 0;
        currentComboTime = 0f;

        if (comboTimerBar != null)
            comboTimerBar.fillAmount = 0f;

        if (comboCounter != null)
        {
            comboCounter.enabled = false;
            comboCounterTransform.localPosition = comboCounterOriginalPosition;
            comboCounterTransform.localScale = comboCounterOriginalScale;
            comboCounter.color = comboCounterOriginalColor;
        }

        if (comboShakeCoroutine != null)
        {
            StopCoroutine(comboShakeCoroutine);
            comboShakeCoroutine = null;
        }

        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
            scaleCoroutine = null;
        }

        if (colorCoroutine != null)
        {
            StopCoroutine(colorCoroutine);
            colorCoroutine = null;
        }

        OnComboChanged?.Invoke(currentCombo);
    }

    private void OnConfirmAction()
    {
        if (circle.AngleWithinBounds(cursor.CurrentRotation))
        {
            if (reactions != null)
                reactions.ShowHit();

            UpdateCombo();

            anticipationBar.PositiveAnticipation();
            RuntimeManager.PlayOneShot(correctSound);

            SpawnParticles(successParticles);
            circle.PlayScaleAnimation();
        }
        else
        {
            if (reactions != null)
                reactions.ShowMiss();

            ResetCombo();

            anticipationBar.NegativeAnticipation();
            RuntimeManager.PlayOneShot(incorrectSound);

            SpawnParticles(unsuccessfulParticles);
            ShakeOverlay();
        }

        circle.SetNext();
        cursor.SetNext();
        cursor.OnClicked();
    }

    private void ResetState()
    {
        ResetCombo();

        anticipationBar.ResetState();
        circle.ResetState();
        cursor.ResetState();

    }

    private void Lose()
    {
        RuntimeManager.PlayOneShot(loseSound);
        OnLose?.Invoke();
        ResetState();
        //EndQTE();
        Debug.Log("Lose");
        //HideMenu();
    }

    private void Win()
    {
        RuntimeManager.PlayOneShot(winSound);
        OnWin?.Invoke();
        ResetState();
        EndQTE();
        Debug.Log("Win");
        winEvent.Invoke();
        HideMenu();
    }
}