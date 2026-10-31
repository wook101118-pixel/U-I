using System;

namespace sung_wook.FileExplorer
{
    public enum WindowVisibility
    {
        Visible,
        Minimized,
        Closed
    }

    public sealed class ExplorerWindowState
    {
        public WindowVisibility  Visibility { get; private set; } = WindowVisibility.Visible;
        public bool              IsMaximized {get; private set;} = false;
        public bool              IsVisible => Visibility == WindowVisibility.Visible;
        public event Action      Changed;

        public void Open()
        {
            if (IsVisible)
            {
                return;
            }
        
            Visibility = WindowVisibility.Visible;
            Changed?.Invoke();
        }

        public void Minimize()
        {
            if (!IsVisible)
            {
                return;
            }
        
            Visibility = WindowVisibility.Minimized;
            Changed?.Invoke();
        }

        public void Close()
        {
            if (Visibility == WindowVisibility.Closed)
            {
                return;
            }
            Visibility = WindowVisibility.Closed;
            IsMaximized = false;
            Changed?.Invoke();
        }

        public void ToggleMaximize()
        {
            if (!IsVisible)
            {
                return;
            }
            IsMaximized = !IsMaximized;
            Changed?.Invoke();
        }
    }    
}

