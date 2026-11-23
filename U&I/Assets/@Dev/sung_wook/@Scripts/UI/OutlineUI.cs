using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace sung_wook
{
    public class OutlineUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        private Image outLineImage;

        private void Awake()
        {
            outLineImage.enabled = false;
        }

        private void OnDisable()
        {
            if (outLineImage != null) outLineImage.enabled = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            outLineImage.enabled = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            outLineImage.enabled = false;
        }
    }
}