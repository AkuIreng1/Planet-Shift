using System.Collections;
using UnityEngine;

public class GameplayEntryTransition : MonoBehaviour
{
    public CanvasGroup fadeCanvasGroup;
    public float fadeInDuration = 1.2f;

    IEnumerator Start()
    {
        if (fadeCanvasGroup == null) yield break;

        fadeCanvasGroup.alpha = 1f;
        float elapsed = 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            fadeCanvasGroup.alpha = 1f - Mathf.SmoothStep(0f, 1f, elapsed / fadeInDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}