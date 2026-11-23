using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(FileItemDragHandler))]
public class FileItemView : MonoBehaviour, IPointerClickHandler, IDropHandler, sung_wook.ITooltipSource
{
    [SerializeField]
    private TextMeshProUGUI fileNameText;
    [SerializeField]
    private TextMeshProUGUI fileKindText;
    [SerializeField]
    private Image fileIcon;

    [SerializeField]
    private Image statusBadge;
    [SerializeField]
    private Sprite lockBadge;
    [SerializeField]
    private Sprite zipBadge;
    [SerializeField]
    private Sprite exeBadge;
    [SerializeField]
    private Sprite corruptBadge;

    private FileBrowserController browserController;

    public string NodeId { get; private set; }

    public void Bind(
        FileBrowserController browser,
        FileNode node,
        Sprite icon,
        RectTransform dragLayer)
    {
        browserController = browser;
        NodeId = node.Id;

        fileNameText.text = node.Name;
        fileIcon.sprite = icon;
        fileIcon.enabled = icon != null;
        UpdateStatus();

        GetComponent<FileItemDragHandler>()
            .Initialize(browser, this, dragLayer);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            browserController.SelectFile(NodeId);
            browserController.ShowContextMenu(NodeId, eventData.position);
            return;
        }

        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        browserController.SelectFile(NodeId);

        if (eventData.clickCount >= 2)
        {
            browserController.TryExecute(NodeId);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        var source = eventData.pointerDrag;
        var state  = browserController != null ? browserController.State : null;

        if (state != null && source != null && source != gameObject &&
            source.TryGetComponent(out FileItemView item) &&
            source.TryGetComponent(out FileItemDragHandler drag) && drag.IsDragging)
        {
            if (state.CanUnlockWith(NodeId, item.NodeId))
            {
                browserController.Unlock(NodeId, item.NodeId);
                return;
            }

            if (state.IsZip(NodeId))
            {
                browserController.AddToZip(item.NodeId, NodeId);
                return;
            }
        }

        if (transform.parent != null)
        {
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.dropHandler);
        }
    }

    private void Update()
    {
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        var state = browserController != null ? browserController.State : null;
        if (state == null || string.IsNullOrEmpty(NodeId)) return;

        string kind  = ExplorerMessages.KindFile;
        Color  color = Color.white;
        Sprite badge = null;

        if (state.IsZip(NodeId))
        {
            int count    = state.GetZipContents(NodeId).Count;
            int capacity = state.GetZipCapacity(NodeId);
            bool locked  = state.IsLocked(NodeId);
            kind  = ExplorerMessages.KindZip(locked, count, capacity);
            badge = locked ? lockBadge : zipBadge;
        }
        else if (state.IsLocked(NodeId))
        {
            kind  = ExplorerMessages.KindLocked;
            color = new Color(0.55f, 0.55f, 0.55f, 1f);
            badge = lockBadge;
        }
        else if (state.IsCorrupted(NodeId))
        {
            float progress = state.GetRepairProgress(NodeId);
            kind  = progress > 0f ? ExplorerMessages.KindRepairing(Mathf.FloorToInt(progress * 100f)) : ExplorerMessages.KindCorrupted;
            color = new Color(1f, 0.45f, 0.45f, 1f);
            badge = corruptBadge;
        }
        else if (state.FileDefines.TryGetValue(NodeId, out var define) && define != null && define.executable)
        {
            kind  = ExplorerMessages.KindExecutable;
            badge = exeBadge;
        }

        if (fileKindText != null && fileKindText.text != kind) fileKindText.text = kind;
        if (fileIcon != null) fileIcon.color = color;
        if (statusBadge != null)
        {
            statusBadge.sprite  = badge;
            statusBadge.enabled = badge != null;
        }
    }

    public string GetTooltipText() => BuildTooltip();

    private string BuildTooltip()
    {
        var service = browserController != null ? browserController.Service : null;
        if (service == null || !service.TryGetNode(NodeId, out var node)) return fileNameText.text;

        var lines = new List<string> { node.Name };

        if (node.ParentId != null && service.TryGetNode(node.ParentId, out var parent) &&
            node.ParentId != FileSystemService.RootId)
        {
            lines.Add($"지금 위치: {parent.Name}");
        }

        var state = browserController.State;
        if (state != null && state.FileDefines.TryGetValue(NodeId, out var define))
        {
            var places = WorldSlot.All
                .Where(slot => slot != null && slot.Accepts(define))
                .Select(slot => service.TryGetNode(slot.SlotFolderId, out var folder) ? folder.Name : slot.SlotFolderId)
                .Distinct()
                .ToList();

            if (places.Count > 0) lines.Add($"넣을 수 있는 곳: {string.Join(", ", places)}");

            if (state.IsZip(NodeId))
            {
                var names = state.GetZipContents(NodeId)
                    .Select(id => state.FileDefines.TryGetValue(id, out var d) && d != null ? d.fileName : id);
                lines.Add($"들어 있는 파일: {string.Join(", ", names)}");
            }
        }

        return string.Join("\n", lines);
    }
}
