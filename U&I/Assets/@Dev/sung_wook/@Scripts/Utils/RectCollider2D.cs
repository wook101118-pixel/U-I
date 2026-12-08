using UnityEngine;

namespace sung_wook.Utils
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform), typeof(BoxCollider2D))]
    public class RectCollider2D : MonoBehaviour
    {
        private RectTransform rectTransform;
        private BoxCollider2D box;

        private void OnEnable()
        {
            Fit();
        }

        private void OnRectTransformDimensionsChange()
        {
            Fit();
        }

        private void Fit()
        {
            if (rectTransform == null) rectTransform = (RectTransform)transform;
            if (box == null) box = GetComponent<BoxCollider2D>();

            Rect rect = rectTransform.rect;
            if (box.size == rect.size && box.offset == rect.center) return;

            box.size   = rect.size;
            box.offset = rect.center;
        }
    }
}
