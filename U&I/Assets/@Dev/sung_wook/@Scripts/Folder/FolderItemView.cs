using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FolderItemView : MonoBehaviour, sung_wook.ITooltipSource
{
    [SerializeField]
    private TextMeshProUGUI folderNameText;
    [SerializeField]
    private Image folderIcon;
    [SerializeField]
    private FolderDropTarget dropTarget;
    [SerializeField]
    private Color rejectedColor = Color.red;
    [SerializeField]
    private float rejectedFlashTime = 0.35f;

    [Header("Tree")]
    [SerializeField]
    private Button foldoutButton;
    [SerializeField]
    private RectTransform foldoutArrow;
    [SerializeField]
    private HorizontalLayoutGroup layoutGroup;
    [SerializeField]
    private float indentPerLevel = 12f;

    private int basePaddingLeft = -1;
    private string treeKey;

    private FileBrowserController browserController;
    private FileSystemService service;
    private string folderId;
    private string folderName;
    private Color defaultColor;
    private Coroutine flashRoutine;

    public void Bind(FileBrowserController browser, string folderId, FolderDefineSO define)
    {
        Unsubscribe();

        browserController = browser;
        this.folderId = folderId;
        defaultColor = folderNameText.color;

        folderIcon.sprite = define.folderIcon;
        folderIcon.enabled = define.folderIcon != null;

        dropTarget.Bind(browser, folderId);
        dropTarget.enabled = true;

        service = browser.Service;
        folderName = GetDisplayName(define);

        if (service != null)
        {
            service.Changed += UpdateLabel;
            service.MoveRejectedByRule += HandleMoveRejectedByRule;
        }

        browserController.MoveRejectedByCapacity += HandleMoveRejected;

        if (foldoutButton != null) foldoutButton.gameObject.SetActive(false);

        UpdateLabel();
    }

    public void OpenFolder()
    {
        browserController.OpenFolder(folderId);
    }

    public void BindVirtual(FileBrowserController browser, string openFolderId, string label, Sprite icon)
    {
        Unsubscribe();

        browserController = browser;
        folderId          = openFolderId;
        folderName        = label;
        service           = null;
        defaultColor      = folderNameText.color;

        folderIcon.sprite  = icon;
        folderIcon.enabled = icon != null;

        dropTarget.Bind(browser, openFolderId);
        dropTarget.enabled = false;

        if (foldoutButton != null) foldoutButton.gameObject.SetActive(false);

        folderNameText.text = label;
    }

    #region Tooltip

    public string GetTooltipText() => BuildTooltip();

    private string BuildTooltip()
    {
        if (service == null || !service.TryGetNode(folderId, out var node)) return folderName;

        var lines = new List<string> { node.Name };

        int capacity = service.GetCapacity(folderId);
        if (capacity > 0)
        {
            lines.Add($"파일: {service.GetFileCount(folderId)}/{capacity}");
        }

        var slot = WorldSlot.Find(folderId);
        if (slot != null)
        {
            var accepted = slot.AcceptedFiles.Where(f => f != null).Select(f => f.fileName).Distinct().ToList();
            if (accepted.Count > 0) lines.Add($"넣을 수 있는 파일: {string.Join(", ", accepted)}");
            lines.Add("파일을 넣으면 월드에 나타납니다");
        }
        else if (WorldSlot.All.Any(s => s != null && s.ParentFolderId == folderId))
        {
            lines.Add("이 안의 슬롯 폴더에 파일을 넣으세요");
        }

        return string.Join("\n", lines);
    }

    #endregion

    #region Tree

    public void ConfigureTree(int depth, bool hasChildren, bool expanded, string key = null)
    {
        treeKey = key ?? folderId;

        if (foldoutButton != null)
        {
            foldoutButton.gameObject.SetActive(true);
            foldoutButton.onClick.RemoveListener(ToggleExpanded);
            foldoutButton.onClick.AddListener(ToggleExpanded);
        }

        SetFoldoutVisible(hasChildren);

        if (layoutGroup == null) layoutGroup = GetComponent<HorizontalLayoutGroup>();
        if (layoutGroup != null)
        {
            if (basePaddingLeft < 0) basePaddingLeft = layoutGroup.padding.left;
            layoutGroup.padding.left = basePaddingLeft + Mathf.RoundToInt(depth * indentPerLevel);
            LayoutRebuilder.MarkLayoutForRebuild((RectTransform)transform);
        }

        SetExpanded(expanded);
    }

    public void SetExpanded(bool expanded)
    {
        var arrow = foldoutArrow != null ? foldoutArrow : foldoutButton != null ? (RectTransform)foldoutButton.transform : null;
        if (arrow != null)
        {
            arrow.localRotation = Quaternion.Euler(0f, 0f, expanded ? 0f : 90f);
        }
    }

    private void SetFoldoutVisible(bool visible)
    {
        if (foldoutButton == null) return;

        foldoutButton.interactable = visible;

        if (foldoutButton.targetGraphic != null)
        {
            foldoutButton.targetGraphic.enabled = visible;
        }

        foreach (var outline in foldoutButton.GetComponentsInChildren<sung_wook.OutlineUI>(true))
        {
            outline.enabled = visible;
        }
    }

    private void ToggleExpanded()
    {
        browserController?.ToggleFolderExpanded(treeKey ?? folderId);
    }

    #endregion
    private void UpdateLabel()
    {
        int capacity = service != null ? service.GetCapacity(folderId) : 0;

        folderNameText.text = capacity > 0
            ? $"{folderName} {service.GetFileCount(folderId)}/{capacity}"
            : folderName;
    }

    private string GetDisplayName(FolderDefineSO define)
    {
        return service != null && service.TryGetNode(folderId, out var node) ? node.Name : define.folderName;
    }

    private void HandleMoveRejectedByRule(string fileId, string rejectedFolderId)
    {
        HandleMoveRejected(rejectedFolderId);
    }

    private void HandleMoveRejected(string rejectedFolderId)
    {
        if (rejectedFolderId != folderId || !isActiveAndEnabled)
        {
            return;
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRejected());
    }

    private IEnumerator FlashRejected()
    {
        folderNameText.color = rejectedColor;

        yield return new WaitForSecondsRealtime(rejectedFlashTime);

        folderNameText.color = defaultColor;
        flashRoutine = null;
    }

    private void OnDisable()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
            folderNameText.color = defaultColor;
        }
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        if (service != null)
        {
            service.Changed -= UpdateLabel;
            service.MoveRejectedByRule -= HandleMoveRejectedByRule;
        }

        if (browserController != null)
        {
            browserController.MoveRejectedByCapacity -= HandleMoveRejected;
        }

        if (foldoutButton != null)
        {
            foldoutButton.onClick.RemoveListener(ToggleExpanded);
        }
    }
}
