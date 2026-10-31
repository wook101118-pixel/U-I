using UnityEngine;
using UnityEngine.UI;

namespace sung_wook
{
    public class ChromeButton : buttonBase
    {
        [SerializeField]
        private GameObject googleImage;
        
        private void OnEnable()
        {
            button.onClick.AddListener(ToggleGoogle);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(ToggleGoogle);
        }

        private void ToggleGoogle()
        {
            googleImage.SetActive(!googleImage.activeSelf);
        }
    }
}
