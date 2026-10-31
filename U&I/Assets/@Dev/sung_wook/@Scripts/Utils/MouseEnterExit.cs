using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace sung_wook.Utils
{
    public class MouseEnterExit : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public static MouseEnterExit Instance;
        
        public event Action OnMouseEnter;
        public event Action OnMouseExit;
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            OnMouseEnter?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnMouseExit?.Invoke();
        }
    }
}