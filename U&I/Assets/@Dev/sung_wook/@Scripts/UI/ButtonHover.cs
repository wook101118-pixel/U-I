using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Sprite previousImage;
    [SerializeField]
    private Sprite highlightImage;
    [SerializeField]
    private Button hoverButton;
    [SerializeField]
    private TextMeshProUGUI text;

    private float previsousTextPosY;
    
    private float previousHeight;
   
    public void OnPointerEnter(PointerEventData eventData)
    {
        previousImage = hoverButton.image.sprite;
        var hoverRect = hoverButton.GetComponent<RectTransform>();
        previousHeight = hoverRect.rect.height;
        hoverRect.sizeDelta = new Vector2(hoverRect.rect.width, previousHeight + 60);
        
        previsousTextPosY = text.GetComponent<RectTransform>().anchoredPosition.y;
        text.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, previsousTextPosY - 25);
        
        hoverButton.image.sprite = highlightImage;
        SoundManager.Instance.PlaySFX((int)SfxId.TooltipShow);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        var hoverRect = hoverButton.GetComponent<RectTransform>();
        hoverButton.image.sprite = previousImage;
        hoverRect.sizeDelta = new Vector2(hoverRect.rect.width, previousHeight);
        
        text.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, previsousTextPosY);
        SoundManager.Instance.PlaySFX((int)SfxId.TooltipHide);
    }
}
