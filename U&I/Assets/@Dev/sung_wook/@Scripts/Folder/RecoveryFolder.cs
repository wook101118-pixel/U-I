using System.Collections.Generic;
using UnityEngine;

public class RecoveryFolder : MonoBehaviour
{
    [SerializeField] private FileSystemState state;
    [SerializeField] private string          folderId    = "recovery";
    [SerializeField] private float           recoverTime = 3f;

    public string FolderId => folderId;

    private readonly HashSet<string> _inside   = new();
    private readonly List<string>    _previous = new();

    private void Update()
    {
        if (state == null || !state.IsInitialized) return;

        var service = state.Service;
        if (!service.TryGetNode(folderId, out var folder) || !folder.IsFolder) return;

        _previous.Clear();
        _previous.AddRange(_inside);
        _inside.Clear();

        float step = Time.deltaTime / Mathf.Max(0.01f, recoverTime);

        foreach (var node in service.GetChildren(folderId))
        {
            if (node.IsFolder || !state.IsCorrupted(node.Id)) continue;

            _inside.Add(node.Id);

            float progress = state.GetRepairProgress(node.Id) + step;
            if (progress >= 1f)
            {
                state.SetCorrupted(node.Id, false);
                sung_wook.ExplorerTooltip.Notify(ExplorerMessages.Repaired(node.Name));
            }
            else                state.SetRepairProgress(node.Id, progress);
        }

        foreach (var id in _previous)
        {
            if (!_inside.Contains(id)) state.SetRepairProgress(id, 0f);
        }
    }
}
