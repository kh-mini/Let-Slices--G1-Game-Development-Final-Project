using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PopupAnimator : MonoBehaviour
{
    public float inDuration = 0.35f;
    public float outDuration = 0.25f;
    public float totalDuration = 1.5f;   // set equal to GameManager's Popup Duration
    public float shakeAmount = 15f;

    private CanvasGroup group;
    private RectTransform rect;
    private Vector2 basePos;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        rect = GetComponent<RectTransform>();
        basePos = rect.anchoredPosition;
    }

    private void OnEnable()
    {
        StopAllCoroutines();
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        // 1. Pop in with a bounce
        float t = 0f;
        while (t < inDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / inDuration);
            transform.localScale = Vector3.one * EaseOutBack(k);
            group.alpha = k;
            yield return null;
        }

        transform.localScale = Vector3.one;
        group.alpha = 1f;

        // 2. Hold, shaking at the start
        float hold = Mathf.Max(0f, totalDuration - inDuration - outDuration);
        float elapsed = 0f;
        while (elapsed < hold)
        {
            elapsed += Time.unscaledDeltaTime;
            float falloff = 1f - Mathf.Clamp01(elapsed / 0.4f);
            rect.anchoredPosition = basePos + Random.insideUnitCircle * shakeAmount * falloff;
            yield return null;
        }

        rect.anchoredPosition = basePos;

        // 3. Shrink and fade out
        t = 0f;
        while (t < outDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / outDuration);
            transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.8f, k);
            group.alpha = 1f - k;
            yield return null;
        }
    }

    // Overshoots slightly, then settles: the "bounce"
    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3) + c1 * Mathf.Pow(t - 1f, 2);
    }
}