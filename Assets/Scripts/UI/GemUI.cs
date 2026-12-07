
using TMPro;
using UnityEngine;
using System.Collections;

public class GemUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text gemText;
    public CanvasGroup canvasGroup;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;
    public float displayDuration = 3f;

    private Coroutine fadeCoroutine;

    private void Start()
    {
        canvasGroup.alpha = 0f;

        GemManager.Instance.OnGemsChanged += UpdateGemText;
    }

    private void UpdateGemText(int amount)
    {
        gemText.text = "Gems: " + amount;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(ShowGemCounter());
    }

    private IEnumerator ShowGemCounter()
    {
        // Fade in
        yield return Fade(0f, 1f);

        // Stay visible
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        yield return Fade(1f, 0f);

        fadeCoroutine = null;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        canvasGroup.alpha = endAlpha;
    }

    private void OnDestroy()
    {
        if (GemManager.Instance != null)
        {
            GemManager.Instance.OnGemsChanged -= UpdateGemText;
        }
    }
}
