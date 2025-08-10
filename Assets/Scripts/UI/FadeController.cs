using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeController : MonoBehaviour
{
    [SerializeField] private Image fadeImage;

    // Переход от прозрачности 0 к 1 за duration секунд
    public IEnumerator FadeOut(float duration)
    {
        float t = 0f;
        Color c = fadeImage.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Clamp01(t / duration);
            fadeImage.color = c;
            yield return null;
        }
    }

    // Переход от 1 к 0
    public IEnumerator FadeIn(float duration)
    {
        float t = 0f;
        Color c = fadeImage.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = 1f - Mathf.Clamp01(t / duration);
            fadeImage.color = c;
            yield return null;
        }
    }
}
