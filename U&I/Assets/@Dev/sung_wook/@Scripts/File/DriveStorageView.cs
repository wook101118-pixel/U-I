using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DriveStorageView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image    icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text detailText;
    [SerializeField] private Slider   bar;
    [SerializeField] private Image    fill;

    [SerializeField] private string label        = "로컬 디스크 (C:)";
    [SerializeField] private string unit         = "GB";
    [SerializeField] private int    sizePerSlot  = 1;
    [SerializeField] private Color  normalColor;
    [SerializeField] private Color  warningColor;
    [SerializeField] private float  warningRatio = 0.9f;

    private FileBrowserController _browser;
    private FileSystemService     _service;
    private string                _openFolderId;

    public void Bind(FileBrowserController browser, string openFolderId, Sprite driveIcon)
    {
        Unsubscribe();

        _browser      = browser;
        _service      = browser != null ? browser.Service : null;
        _openFolderId = openFolderId;

        if (icon != null)
        {
            icon.sprite  = driveIcon;
            icon.enabled = driveIcon != null;
        }

        if (bar != null)
        {
            bar.interactable = false;
            bar.minValue     = 0f;
            bar.maxValue     = 1f;
        }

        if (_service != null) _service.Changed += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        if (_service != null) _service.Changed -= Refresh;
    }

    private void Refresh()
    {
        GetUsage(out int used, out int total);
        float ratio = total > 0 ? Mathf.Clamp01((float)used / total) : 0f;

        int size = Mathf.Max(1, sizePerSlot);
        int free = Mathf.Max(0, total - used);

        if (nameText != null)   nameText.text   = label;
        if (detailText != null) detailText.text = $"{total * size}{unit} 중 {free * size}{unit} 사용 가능";
        if (bar != null)        bar.SetValueWithoutNotify(ratio);
        if (fill != null)       fill.color      = ratio >= warningRatio ? warningColor : normalColor;
    }

    private void GetUsage(out int used, out int total)
    {
        used  = 0;
        total = 0;
        if (_service == null) return;

        var state = _browser != null ? _browser.State : null;
        if (state != null && state.DriveCapacity > 0)
        {
            used  = state.DriveUsed;
            total = state.DriveCapacity;
            return;
        }

        foreach (var slot in WorldSlot.All)
        {
            if (slot == null || !_service.TryGetNode(slot.SlotFolderId, out _)) continue;

            int capacity = _service.GetCapacity(slot.SlotFolderId);
            if (capacity <= 0) capacity = 1;

            total += capacity;
            used  += Mathf.Min(_service.GetFileCount(slot.SlotFolderId), capacity);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || _browser == null) return;

        _browser.OpenFolder(_openFolderId);
    }
}
