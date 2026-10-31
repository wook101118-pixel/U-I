using UnityEngine;
using UnityEngine.UI;

namespace sung_wook.FileExplorer
{
    public class ExplorerWindowInstaller : MonoBehaviour
    {
        [Header("Window View")]
        [SerializeField]
        private ExplorerWindowView windowView;
        
        [Header("Window Control Buttons")]
        [SerializeField]
        private Button minimizeButton;
        [SerializeField]
        private Button maximizeButton;
        [SerializeField]
        private Button closeButton;
        
        [Header("Open Window Buttons")]
        [SerializeField]
        private Button openButton;

        private ExplorerWindowController controller;
        
        private IExplorerWindowCommands commands;

        private bool subscribed = false;

        private void Awake()
        {
            var state = new ExplorerWindowState();
            controller = new ExplorerWindowController(state, windowView);
            commands = controller;
        }

        private void OnEnable()
        {
            SubscribeButtons();
        }

        private void OnDisable()
        {
            UnsubscribeButtons();
        }

        private void OnDestroy()
        {
            UnsubscribeButtons();
            
            controller?.Dispose();
            
            commands = null;
            controller = null;
        }
        
        private void SubscribeButtons()
        {
            minimizeButton.onClick.AddListener(OnMinimizeClicked);
            maximizeButton.onClick.AddListener(OnMaximizeClicked);
            closeButton.onClick.AddListener(OnCloseClicked);
            openButton.onClick.AddListener(OnOpenClicked);
            
            subscribed = true;
        }

        private void UnsubscribeButtons()
        {
            if (!subscribed)
            {
                return;
            }
            
            minimizeButton.onClick.RemoveListener(OnMinimizeClicked);
            maximizeButton.onClick.RemoveListener(OnMaximizeClicked);
            closeButton.onClick.RemoveListener(OnCloseClicked);
            openButton.onClick.RemoveListener(OnOpenClicked);
            
            subscribed = false;
        }

        private void OnMinimizeClicked()
        {
            commands.Minimize();
        }

        private void OnMaximizeClicked()
        {
            commands.ToggleMaximize();
        }
        
        private void OnCloseClicked()
        {
            commands.Close();
        }
        
        private void OnOpenClicked()
        {
            commands.Open();
        }
    }
}