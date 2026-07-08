using System.Collections;
using UnityEngine;

// Handles showing/hiding a tracked hologram when its physical marker
// is found or lost. If a CanvasGroup is assigned, losing tracking will
// smoothly fade the object out instead of just disappearing after a delay
// (this satisfies the "fade out on tracking loss" requirement from the
// project brief). If no CanvasGroup is assigned, the object simply waits
// hideDelay seconds and then deactivates, so re-scanning briefly (e.g. a
// small camera shake) doesn't cause flicker.
public class TrackedObject : MonoBehaviour
{
    [SerializeField]
    private float hideDelay = 1.5f;

    [SerializeField]
    private float fadeDuration = 0.5f;

    [Tooltip("Optional. Assign if this object's visuals live under a UI CanvasGroup and you want a smooth fade-out on tracking loss.")]
    [SerializeField]
    private CanvasGroup canvasGroup;

    private Coroutine hideCoroutine;

    public void Show()
    {
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        gameObject.SetActive(true);

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;
    }

    public void Hide()
    {
        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        hideCoroutine = StartCoroutine(HideRoutine());
    }

    public void ForceHide()
    {
        gameObject.SetActive(false);
    }

    private IEnumerator HideRoutine()
    {
        yield return new WaitForSeconds(hideDelay);

        if (canvasGroup != null)
        {
            float timer = 0f;
            float startAlpha = canvasGroup.alpha;

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, timer / fadeDuration);
                yield return null;
            }

            canvasGroup.alpha = 0f;
        }

        gameObject.SetActive(false);
    }
}