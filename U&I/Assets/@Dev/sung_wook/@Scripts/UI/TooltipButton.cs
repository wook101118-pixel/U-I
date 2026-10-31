using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace sung_wook
{
    public class TooltipButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        private Image tooltipImage;
        [SerializeField]
        private Button button;
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            
        }
    }
}