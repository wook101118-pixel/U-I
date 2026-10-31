using System.Collections;
using UnityEngine;

public class UIShake : MonoBehaviour
{
    [SerializeField]
    private RectTransform  target;

    private Vector2        _originPos;
    private Coroutine      _routine;

    private void Awake()
    {
        _originPos = target.anchoredPosition;
    }

    public void Shake(float duration = 0.6f, float magnitude = 20f)
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }

        target.anchoredPosition = _originPos;

        if (duration <= 0f)
            return;

        _routine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float t = 0;
        
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float fade = 1f - Mathf.Clamp01(t / duration);
            target.anchoredPosition = _originPos + UnityEngine.Random.insideUnitCircle * magnitude * fade;
            yield return null;
        }
        target.anchoredPosition = _originPos;
        _routine = null;
    }
    
    private void OnDisable()
    {
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }

        if (target != null)
            target.anchoredPosition = _originPos;
    }
}
