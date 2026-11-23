using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace sung_wook
{
    public class PixelFontSnapper : MonoBehaviour
    {
        [SerializeField] private float pixelGrid      = 16f;
        [SerializeField] private float rescanInterval = 0.25f;

        private readonly Dictionary<TMP_Text, float> _authoredSizes = new();
        private readonly List<TMP_Text>              _buffer        = new();
        private readonly List<TMP_Text>              _dead          = new();

        private Canvas _rootCanvas;
        private float  _timer;

        private void Awake()
        {
            var canvas = GetComponentInParent<Canvas>();
            _rootCanvas = canvas != null ? canvas.rootCanvas : null;
        }

        private void OnEnable()
        {
            _timer = 0f;
        }

        private void LateUpdate()
        {
            _timer -= Time.unscaledDeltaTime;
            if (_timer > 0f) return;
            _timer = rescanInterval;

            Snap();
        }

        public void Snap()
        {
            if (pixelGrid <= 0f) return;

            GetComponentsInChildren(true, _buffer);

            foreach (var text in _buffer)
            {
                if (!_authoredSizes.TryGetValue(text, out float authored))
                {
                    authored = text.fontSize;
                    _authoredSizes[text] = authored;
                }

                float screenScale = Mathf.Abs(text.transform.lossyScale.y);
                if (screenScale <= 0.0001f) continue;

                float referenceScale = GetReferenceScale(text.transform);
                float wantedPixels   = authored * referenceScale * GetCanvasScale();

                float fontSize = authored;
                if (wantedPixels >= pixelGrid)
                {
                    float snappedPixels = Mathf.Round(wantedPixels / pixelGrid) * pixelGrid;
                    fontSize = snappedPixels / screenScale;
                }

                if (!Mathf.Approximately(text.fontSize, fontSize)) text.fontSize = fontSize;
            }

            _dead.Clear();
            foreach (var key in _authoredSizes.Keys)
            {
                if (key == null) _dead.Add(key);
            }
            foreach (var key in _dead) _authoredSizes.Remove(key);
        }


        private float GetReferenceScale(Transform t)
        {
            float canvasScale = GetCanvasScale();
            return canvasScale > 0.0001f ? Mathf.Abs(t.lossyScale.y) / canvasScale : 1f;
        }


        private float GetCanvasScale()
        {
            return _rootCanvas != null ? _rootCanvas.transform.lossyScale.y : 1f;
        }
    }
}
