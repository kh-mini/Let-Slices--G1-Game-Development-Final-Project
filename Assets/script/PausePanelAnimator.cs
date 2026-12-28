
using System.Collections;
using UnityEngine;

public class PausePanelAnimator : MonoBehaviour
{
    private void OnEnable()
    {
        StartCoroutine(ShowPanel());
    }

    private IEnumerator ShowPanel()
    {
        transform.localScale = Vector3.zero;

        float duration = 0.25f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(time / duration);

            transform.localScale = Vector3.Lerp(
                Vector3.zero,
                Vector3.one,
                progress
            );

            yield return null;
        }

        transform.localScale = Vector3.one;
    }
}
