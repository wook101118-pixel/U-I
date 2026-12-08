using System.Collections;
using sung_wook.Utils;
using UnityEngine;
using UnityEngine.UI;

public class FadeManager : MonoSingleton<FadeManager>
{
    [Header("UI Panel Reference")]
    [SerializeField] private Image fadePanel;

    protected override void Awake()
    {
        base.Awake();

        if (fadePanel == null)
        {
            fadePanel = GetComponent<Image>();
        }
    }
    public IEnumerator FadeInMathod(float _FadeTime)
    {
        if (fadePanel == null) yield break;

        fadePanel.raycastTarget = true;
        float elapsedTime = 0f;
        Color color = fadePanel.color;

        while (elapsedTime < _FadeTime)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, elapsedTime / _FadeTime);
            fadePanel.color = color;
            yield return null;
        }

        color.a = 0f;
        fadePanel.color = color;
        fadePanel.raycastTarget = false;
    }
    public IEnumerator FadeOutMathod(float _FadeTime)
    {
        if (fadePanel == null) yield break;

        fadePanel.raycastTarget = true;
        float elapsedTime = 0f;
        Color color = fadePanel.color;

        while (elapsedTime < _FadeTime)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, elapsedTime / _FadeTime);
            fadePanel.color = color;
            yield return null;
        }

        color.a = 1f;
        fadePanel.color = color;
    }
}