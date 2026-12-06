using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace sung_wook.UI
{
    public class VolumeIndicator : MonoBehaviour
    {
        [SerializeField] private Slider          slider;
        [SerializeField] private Image           icon;
        [SerializeField] private TextMeshProUGUI percent;
        [SerializeField] private Sprite          muteSprite;
        [SerializeField] private Sprite          middleSprite;
        [SerializeField] private Sprite          maxSprite;
        [SerializeField] private float           middleThreshold = 0.5f;
        [SerializeField] private float           pixelScale      = 6f;

        private void OnEnable()
        {
            slider.onValueChanged.AddListener(Refresh);
            Refresh(slider.value);
        }

        private void OnDisable()
        {
            slider.onValueChanged.RemoveListener(Refresh);
        }

        private void Refresh(float value)
        {
            float ratio = Mathf.InverseLerp(slider.minValue, slider.maxValue, value);
            int   shown = Mathf.RoundToInt(ratio * 100f);

            Sprite sprite = shown <= 0 ? muteSprite : ratio < middleThreshold ? middleSprite : maxSprite;
            if (icon.sprite != sprite)
            {
                icon.sprite = sprite;
                icon.rectTransform.sizeDelta = sprite.rect.size * pixelScale;
            }

            percent.text = shown + "%";
        }
    }
}
