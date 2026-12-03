using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace sung_wook
{
    public class buttonBase : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        protected Button button;
        [SerializeField]
        protected Image  tooltipImage;

        protected virtual void Awake()
        {
            tooltipImage.enabled = false;
        }
        
        public virtual void OnPointerEnter(PointerEventData eventData)
        {
            tooltipImage.enabled = true;
            SoundManager.Play(SfxId.TooltipShow);
        }

        public virtual void OnPointerExit(PointerEventData eventData)
        {
            tooltipImage.enabled = false;
            SoundManager.Play(SfxId.TooltipHide);
        }
    }
}