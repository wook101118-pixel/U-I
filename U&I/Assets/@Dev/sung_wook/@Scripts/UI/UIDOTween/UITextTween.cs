using DG.Tweening;
using UnityEngine;

namespace sung_wook.UI
{

    [RequireComponent(typeof(RectTransform))]
    public class UITextTween : MonoBehaviour
    {
        [SerializeField]
        private float height = 10f;
        [SerializeField]
        private float duration = 0.5f;
        [SerializeField]
        private float stepDelay = 0.1f;
        [SerializeField]
        private Ease ease = Ease.InOutSine;

        private RectTransform rect;
        private Tween tween;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
        }

        private void OnEnable()
        {
            tween = rect.DOAnchorPosY(height, duration)
                .SetRelative(true)
                .SetEase(ease)
                .SetLoops(-1, LoopType.Yoyo)
                .SetDelay(transform.GetSiblingIndex() * stepDelay)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnKill(() => tween = null);
        }

        private void OnDisable()
        {
            if (tween == null) return;
            tween.Rewind();
            tween.Kill();
        }
    }
}