using UnityEngine;
using System;

namespace sung_wook.FileExplorer
{
    public sealed class ExplorerWindowView : MonoBehaviour, IExplorerWindowView
    {
        [Header("Window & Workspace")]
        [SerializeField]
        private RectTransform  windowRoot;
        [SerializeField]
        private RectTransform  workArea;
        
        [Header("Moving & Resizing")]
        [SerializeField]
        private Behaviour[]    interactionHandlers = new Behaviour[0];
        
        private bool           initalized  = false;
        private bool           maximized   = false;

        private WindowLayout   normalLayout;
        private bool[]         savedInteractionStates;
        
        public void SetVisible(bool visible)
        {
            EnsureInitialized();
            
            windowRoot.gameObject.SetActive(visible);
        }

        public void SetMaximized(bool maximized)
        {
            EnsureInitialized();

            if (this.maximized == maximized)
            {
                return;
            }

            if (maximized)
            {
                normalLayout = CaptureLayout();
                LockInteraction();
                FillWorkArea();
            }
            else
            {
                RestoreLayout(normalLayout);
                RestoreInteraction();
            }
            
            this.maximized = maximized;
        }

        public void BringToFront()
        {
            EnsureInitialized();

            if (!windowRoot.gameObject.activeInHierarchy)
            {
                return;
            }
            
            windowRoot.SetAsLastSibling();
        }

        private void EnsureInitialized()
        {
            if (initalized)
            {
                return;
            }

            if (interactionHandlers == null)
            {
                interactionHandlers = new Behaviour[0];
            }

            savedInteractionStates = new bool[interactionHandlers.Length];
            
            initalized = true;
        }

        private WindowLayout CaptureLayout()
        {
            return new WindowLayout()
            {
                AnchorMin  = windowRoot.anchorMin,
                AnchorMax  = windowRoot.anchorMax,
                Pivot      = windowRoot.pivot,
                Position   = windowRoot.anchoredPosition,
                SizeDelta  = windowRoot.sizeDelta,
            };
        }

        private void FillWorkArea()
        {
            windowRoot.anchorMin             = Vector2.zero;
            windowRoot.anchorMax             = Vector2.one;
            windowRoot.pivot                 = new Vector2(0.5f, 0.5f);
            windowRoot.sizeDelta             = Vector2.zero;
            windowRoot.anchoredPosition3D = Vector2.zero;
        }

        private void RestoreLayout(WindowLayout layout)
        {
            windowRoot.anchorMin = layout.AnchorMin;
            windowRoot.anchorMax = layout.AnchorMax;
            windowRoot.pivot = layout.Pivot;
            windowRoot.sizeDelta = layout.SizeDelta;
            windowRoot.anchoredPosition3D = layout.Position;
        }

        private void LockInteraction()
        {
            for (int i = 0; i < interactionHandlers.Length; i++)
            {
                Behaviour handler = interactionHandlers[i];

                if (handler == null)
                {
                    continue;
                }
                
                savedInteractionStates[i] = handler.enabled;
                handler.enabled = false;
            }
        }

        private void RestoreInteraction()
        {
            for (int i = 0; i < interactionHandlers.Length; i++)
            {
                Behaviour handler = interactionHandlers[i];

                if (handler == null)
                {
                    continue;
                }
                
                handler.enabled = savedInteractionStates[i];
            }
        }
        
        private struct WindowLayout
        {
            public Vector2 AnchorMin;
            public Vector2 AnchorMax;
            public Vector2 Pivot;
            public Vector2 Position;
            public Vector2 SizeDelta;
        }
    }
}