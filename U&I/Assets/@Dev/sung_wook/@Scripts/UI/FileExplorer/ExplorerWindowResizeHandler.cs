using UnityEngine;
using UnityEngine.EventSystems;

namespace sung_wook.FileExplorer
{

    public enum WindowResizeDirection
    {
        Left,
        Right,
        Bottom,
        Top,
        BottomLeft,
        BottomRight,
        TopLeft,
        TopRight,
    }
    public class ExplorerWindowResizeHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Target")]
        [SerializeField]
        private RectTransform windowRoot;
        [SerializeField]
        private RectTransform workArea;
        
        [Header("Control Resizing Direction")]
        [SerializeField]
        private WindowResizeDirection direction;
        
        [Header("Minimum Size")]
        [SerializeField]
        private Vector2 minimumSize = new Vector2(500f, 300f);
        
        private readonly Vector3[] corners = new Vector3[4];
        
        private Rect originalRect;
        private Rect startRect;

        private Vector2 originalPosition;
        private Vector2 startPointerPosition;
        private Vector2 effectiveMinimum;

        private Camera dragCamera;
        private int activePointerID;
        private bool dragging;

        private bool MovesLeft => direction == WindowResizeDirection.Left ||
                                  direction == WindowResizeDirection.TopLeft ||
                                  direction == WindowResizeDirection.BottomLeft;
        
        private bool MovesRight => direction == WindowResizeDirection.Right ||
                                   direction == WindowResizeDirection.TopRight ||
                                   direction == WindowResizeDirection.BottomRight;
        
        private bool MovesTop => direction == WindowResizeDirection.Top ||
                                 direction == WindowResizeDirection.TopLeft ||
                                 direction == WindowResizeDirection.TopRight;
        
        private bool MovesBottom => direction == WindowResizeDirection.Bottom ||
                                    direction == WindowResizeDirection.BottomLeft ||
                                    direction == WindowResizeDirection.BottomRight;

        private void Awake()
        {
            
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!isActiveAndEnabled || dragging || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            
            Rect area = workArea.rect;

            if (area.width <= 0f || area.height <= 0f)
            {
                return;
            }
            ;
        }

        public void OnDrag(PointerEventData eventData)
        {
            
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            
        }
    }
}