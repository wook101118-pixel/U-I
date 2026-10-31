using System.Collections;
using DynamicPanels;
using UnityEngine;
using UnityEngine.UI;

namespace sung_wook
{
    /// <summary>Owns the Explorer shell. Lives outside the panel so hidden windows can reopen.</summary>
    [DisallowMultipleComponent]
    public class FileWindowController : MonoBehaviour
    {
        [SerializeField]
        private DynamicPanelsCanvas  windowArea;
        [SerializeField] 
        private RectTransform        content;
        [SerializeField] 
        private PanelHeader          titleBar;
        [SerializeField] 
        private Button               minimizeButton;
        [SerializeField]
        private Button               maximizeButton;
        [SerializeField]
        private Button               closeButton;
        [SerializeField]
        private Button               tabCloseButton;
        [SerializeField] 
        private Button               taskbarButton;
        [SerializeField] 
        private Vector2              initialSize = new Vector2(1344f, 756f);
        [SerializeField] 
        private Vector2              minimumSize = new Vector2(500f, 300f);

        private Panel                panel;
        private Vector2              normalPosition;
        private Vector2              normalSize;
        private bool                 maximized;
        private bool                 ready;
        private bool                 openWhenReady = true;

        public Panel                 WindowPanel => panel;
        public bool                  IsMaximized => maximized;
        public bool                  IsMinimized { get; private set; }
        public bool                  IsClosed { get; private set; }

        private IEnumerator Start()
        {
            yield return null;
            windowArea.ForceRebuildLayoutImmediate();
            PanelTab tab = PanelUtils.GetAssociatedTab(content);
            panel = tab != null ? tab.Panel : PanelUtils.CreatePanelFor(content, windowArea);
            tab = panel.GetTab(content);
            tab.Label = "파일";
            tab.MinSize = minimumSize;
            panel.UseContentHeader(titleBar);
            FitMinimumSizeToArea();
            panel.ResizeTo(Vector2.Min(initialSize, AreaSize));
            panel.RectTransform.anchoredPosition = (AreaSize - panel.Size) * 0.5f;

            minimizeButton.onClick.AddListener(Minimize);
            maximizeButton.onClick.AddListener(ToggleMaximize);
            closeButton.onClick.AddListener(Close);
            if (tabCloseButton) tabCloseButton.onClick.AddListener(Close);
            taskbarButton.onClick.AddListener(ToggleFromTaskbar);
            ready = true;
            if (!openWhenReady) Close();
        }

        private Vector2 AreaSize => windowArea.RectTransform.rect.size;

        private void LateUpdate()
        {
            if (!ready) return;
            FitMinimumSizeToArea();
            if (maximized && panel.gameObject.activeInHierarchy)
                FillArea();
        }

        private void FitMinimumSizeToArea()
        {
            // Keep a small Game view from forcing a maximized window outside its desktop.
            panel[0].MinSize = Vector2.Min(minimumSize, AreaSize);
        }

        public void Minimize()
        {
            if (!ready || !panel.gameObject.activeSelf) return;
            panel.SetWindowInteraction(false);
            IsMinimized = true;
            IsClosed = false;
            panel.gameObject.SetActive(false);
        }

        public void Close()
        {
            openWhenReady = false;
            if (!ready) return;
            panel.SetWindowInteraction(false);
            IsClosed = true;
            IsMinimized = false;
            // Retain the shell and its content so the taskbar can reopen it without data loss.
            panel.gameObject.SetActive(false);
        }

        public void Open()
        {
            openWhenReady = true;
            if (!ready) return;
            IsClosed = false;
            IsMinimized = false;
            panel.gameObject.SetActive(true);
            panel.SetWindowInteraction(!maximized);
            if (maximized) FillArea();
            else windowArea.UnanchoredPanelGroup.RestrictPanelToBounds(panel);
            panel.BringForward();
        }

        public void ToggleFromTaskbar()
        {
            if (ready && panel.gameObject.activeSelf) Minimize();
            else Open();
        }

        public void ToggleMaximize()
        {
            if (!ready) return;
            if (!panel.gameObject.activeSelf) Open();
            if (!maximized)
            {
                normalPosition = panel.Position;
                normalSize = panel.Size;
                maximized = true;
                panel.SetWindowInteraction(false);
                FillArea();
            }
            else
            {
                maximized = false;
                panel.SetWindowInteraction(true);
                panel.ResizeTo(Vector2.Min(normalSize, AreaSize));
                panel.RectTransform.anchoredPosition = normalPosition;
                windowArea.UnanchoredPanelGroup.RestrictPanelToBounds(panel);
            }
            panel.BringForward();
        }

        private void FillArea()
        {
            if (panel.Size != AreaSize) panel.ResizeTo(AreaSize);
            panel.RectTransform.anchoredPosition = Vector2.zero;
        }

        private void OnDestroy()
        {
            if (minimizeButton) minimizeButton.onClick.RemoveListener(Minimize);
            if (maximizeButton) maximizeButton.onClick.RemoveListener(ToggleMaximize);
            if (closeButton) closeButton.onClick.RemoveListener(Close);
            if (tabCloseButton) tabCloseButton.onClick.RemoveListener(Close);
            if (taskbarButton) taskbarButton.onClick.RemoveListener(ToggleFromTaskbar);
        }
    }
}
