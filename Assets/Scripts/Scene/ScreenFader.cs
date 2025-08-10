using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            canvasGroup = GetComponent<CanvasGroup>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator FadeOut(float duration = 0.5f)
    {
        yield return Fade(1f, 0f, duration);
    }

    public IEnumerator FadeIn(float duration = 0.5f)
    {
        yield return Fade(0f, 1f, duration);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float time = 0f;
        canvasGroup.alpha = from;

        while (time < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(from, to, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}
