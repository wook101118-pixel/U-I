using System;

namespace sung_wook.FileExplorer
{
    public sealed class ExplorerWindowController : IExplorerWindowCommands, IDisposable
    {
        private readonly ExplorerWindowState  state;
        private readonly IExplorerWindowView  view;

        private bool                          disposed;

        public ExplorerWindowController(ExplorerWindowState state, IExplorerWindowView view)
        {
            this.state = state;
            this.view = view;
            
            ApplyState();

            this.state.Changed += ApplyState;
        }
        
        public void Open()
        {
            state.Open();
            
            view.BringToFront();
        }

        public void Minimize()
        {
            state.Minimize();
        }

        public void Close()
        {
            state.Close();
        }

        public void ToggleMaximize()
        {
            if (!state.IsVisible)
            {
                return;
            }
            
            state.ToggleMaximize();
            view.BringToFront();
        }
        
        private void ApplyState()
        {
            view.SetMaximized(state.IsMaximized);
            view.SetVisible(state.IsVisible);
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }
            
            state.Changed -= ApplyState;
            disposed = true;
        }
    }
}