namespace sung_wook.FileExplorer
{
    public interface IExplorerWindowView
    {
        void SetVisible(bool visible);
        void SetMaximized(bool maximized);
        void BringToFront();
    }
}