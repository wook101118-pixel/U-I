using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class BreadcrumbSegment : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private TMP_Text                         label;
    [SerializeField]                             
    private sung_wook.OutlineUI      outline;
                                                         
    private FileBrowserController      _browser;
    private string                                _folderId;
    private bool                                  _clickable;

    public void SetFolder(FileBrowserController browser, string folderId, string text, bool clickable)
    {
        _browser   = browser;
        _folderId  = folderId;
        _clickable = clickable;

        label.text          = text;
        label.raycastTarget = true;
        if (outline != null) outline.enabled = clickable;
    }

    public void SetSeparator(string text)
    {
        _browser   = null;
        _folderId  = null;
        _clickable = false;

        label.text          = text;
        label.raycastTarget = false;
        if (outline != null) outline.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_clickable || eventData.button != PointerEventData.InputButton.Left || _browser == null) return;

        _browser.OpenFolder(_folderId);
    }
}
