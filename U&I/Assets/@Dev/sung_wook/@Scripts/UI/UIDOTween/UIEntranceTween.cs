using DG.Tweening;
using UnityEngine;

namespace sung_wook.UI
{
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class UIEntranceTween : MonoBehaviour
    {
        [SerializeField] 
        private Vector2 startOffset = new Vector2(0f, -200f);
        [SerializeField] 
        private float duration = 0.6f;
        [SerializeField] 
        private float delay;
        [SerializeField] 
        private Ease ease = Ease.OutBounce;
        [SerializeField]
        private float Amplitude;
        [SerializeField]
        private float period;

        private RectTransform rect;
        private CanvasGroup canvasGroup;
        private Sequence sequence;
        private Vector2 targetPosition;
        private float targetAlpha;
        private bool originalInteractable;
        private bool originalBlocksRaycasts;
        private bool initialized;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            targetAlpha = canvasGroup.alpha;
            originalInteractable = canvasGroup.interactable;
            originalBlocksRaycasts = canvasGroup.blocksRaycasts;
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        private void Start()
        {
            Canvas.ForceUpdateCanvases();
            targetPosition = rect.anchoredPosition;
            initialized = true;
            rect.anchoredPosition = targetPosition + startOffset;

            sequence = DOTween.Sequence()
                .SetUpdate(false)
                .SetDelay(delay)
                .Append(rect.DOAnchorPos(targetPosition, duration).SetEase(ease, Amplitude, period))
                .Join(canvasGroup.DOFade(targetAlpha, duration).SetEase(Ease.OutQuad))
                .OnComplete(Restore)
                .OnKill(() => sequence = null);
        }

        private void Restore()
        {
            rect.anchoredPosition = targetPosition;
            canvasGroup.alpha = targetAlpha;
            canvasGroup.interactable = originalInteractable;
            canvasGroup.blocksRaycasts = originalBlocksRaycasts;
        }

        private void OnDisable()
        {
            sequence?.Kill();
            if (initialized) Restore();
        }
    }
}