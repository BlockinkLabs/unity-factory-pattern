
using System.Collections;
using TMPro;
using UnityEngine;

public class HealthBlur : HealthGraphics
{
    [Header("Blur")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float effectDuration;

    protected override void OnHealthChange(int value)
    {
        StopAllCoroutines();
        StartCoroutine(BlurHandler());
    }

    private IEnumerator BlurHandler()
    {
        float current = canvasGroup.alpha;
        float delta = 1.0f - current;
        float duration = delta * effectDuration;
        float elapsed = 0;

        while (elapsed < duration)
        {
            float alpha = elapsed / duration;
            canvasGroup.alpha = current + delta * alpha;
            elapsed += Time.deltaTime;
            yield return 0;
        }

        elapsed = 0;
        while (elapsed < effectDuration)
        {
            canvasGroup.alpha = 1.0f - elapsed / effectDuration;
            elapsed += Time.deltaTime;
            yield return 0;
        }

        canvasGroup.alpha = 0;
    }
}
