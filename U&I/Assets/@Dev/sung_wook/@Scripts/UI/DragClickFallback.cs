using UnityEngine;
using UnityEngine.EventSystems;

public class DragClickFallback : MonoBehaviour, IEndDragHandler
{
    public void OnEndDrag(PointerEventData eventData)
    {
        ClickFallback.TryClick(eventData);
    }
}
