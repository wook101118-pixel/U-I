using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace sung_wook.FileExplorer
{
    public sealed class ExplorerWindowDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField]
        private RectTransform       windowRoot;
        [SerializeField]
        private RectTransform       workArea;
        
        private readonly Vector3[]  corners = new Vector3[4];

        private Vector2             startPointerPosition;
        private Vector2             startWindowPosition;
        
        private Camera              dragCamera;
        private int                 activePointerID;
        private bool                dragging;

        private void Awake()
        {
            
        }

        private void OnDisable()
        {
            dragging = false;
            dragCamera = null;
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!isActiveAndEnabled || dragging || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            
            GameObject pressedObject = eventData.pointerPressRaycast.gameObject;

            if (pressedObject != null && pressedObject.GetComponentInParent<Selectable>() != null)
            {
                return;
            }
            
            dragCamera = eventData.pressEventCamera;

            if (!TryGetPointerPosition(eventData, out startPointerPosition))
            {
                return;
            }
            
            startWindowPosition = windowRoot.anchoredPosition;
            activePointerID = eventData.pointerId;
            dragging = true;
            
            windowRoot.SetAsLastSibling();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isActiveAndEnabled || dragging || eventData.pointerId != activePointerID)
            {
                return;
            }

            if (!TryGetPointerPosition(eventData, out Vector2 pointerPosition))
            {
                return;
            }
            
            Vector2 delta = pointerPosition - startPointerPosition;
            
            windowRoot.anchoredPosition = startWindowPosition + delta;
            
            KeepInsideWorkArea();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerID)
            {
                dragging = false;
            }
        }
        
        private bool TryGetPointerPosition(PointerEventData eventData, out Vector2 position)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(workArea, eventData.position, dragCamera, out position);
        }

        private void KeepInsideWorkArea()
        {
            windowRoot.GetWorldCorners(corners);
            
            Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

            foreach (var corner in corners)
            {
                Vector3 local = workArea.InverseTransformPoint(corner);
                Vector2 point = new Vector2(local.x, local.y);
                
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }

            Rect area = workArea.rect;
            Vector2 correction = Vector2.zero;

            if (max.x - min.x > area.width)
            {
                correction.x = max.x - min.x;
            }
            else if (min.x < area.xMin)
            {
                correction.x = area.xMin - min.x;
            }
            else if (max.x > area.xMax)
            {
                correction.x = area.xMax - min.x;
            }

            if (max.y - min.y > area.height)
            {
                correction.y = area.yMax - max.y;
            }
            else if (min.y < area.yMin)
            {
                correction.y = area.yMin - min.y;
            }
            else if (max.y > area.yMax)
            {
                correction.y = area.yMax - max.y;
            }
            
            windowRoot.anchoredPosition += correction;
        }
    }
}