using UnityEngine;
using UnityEngine.UI;

namespace sung_wook.UI
{
    public class LoadingDotElement : MonoBehaviour
    {
        private Image dotImage;
        private Image DotImage => dotImage != null ? dotImage : dotImage = GetComponent<Image>();

        public void Show() => DotImage.enabled = true;
        public void Hide() => DotImage.enabled = false;
    }
}