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

        if (fileKindText != null) fileKindText.text = ExplorerMessages.KindFile;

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
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (transform.parent != null)
        {
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.dropHandler);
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
        }

        return string.Join("\n", lines);
    }
}
