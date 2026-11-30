using System;
using System.Collections.Generic;
using UnityEngine;

public class WorldSlot : MonoBehaviour
{
    [Serializable]
    private struct SlotEntry
    {
        public FileDefineSO         file;
        public BuildingConstruction result;
    }

    [SerializeField] private FileSystemState state;
    [SerializeField] private string          slotFolderId;
    [SerializeField] private SlotEntry[]     entries = Array.Empty<SlotEntry>();
    [SerializeField] private LayerMask       blockingLayers = ~0;
    [SerializeField] private bool            showPreview = true;

    [Header("Mirror Slot")]
    [SerializeField] private WorldSlot mirrorOf;
    [SerializeField] private Transform mirrorAxis;

    private FileSystemService           _service;
    private string                      _parentFolderId;
    private FileSystemService.MoveRule  _slotRule;
    private FileSystemService.MoveRule  _parentRule;
    private bool[]                      _lastContains;
    private bool                        _mirrorBuilt;

    public string SlotFolderId   => slotFolderId;
    public string ParentFolderId => _parentFolderId;

    private static readonly List<WorldSlot> Slots = new();
    public static IReadOnlyList<WorldSlot> All => Slots;

    public static WorldSlot Find(string folderId)
    {
        foreach (var slot in Slots)
        {
            if (slot != null && slot.slotFolderId == folderId) return slot;
        }
        return null;
    }

    private void Awake()
    {
        Slots.Add(this);
    }

    private void Start()
    {
        if (state == null || !state.IsInitialized ||
            !state.Service.TryGetNode(slotFolderId, out var folder) || !folder.IsFolder)
        {
            Debug.LogWarning($"[WorldSlot] '{name}' 의 슬롯 폴더 '{slotFolderId}' 를 찾을 수 없습니다.", this);
            enabled = false;
            return;
        }

        foreach (var slot in Slots) slot.BuildMirrorEntries();

        _service        = state.Service;
        _parentFolderId = folder.ParentId;
        _lastContains   = new bool[entries.Length];

        _slotRule   = CanEnterSlot;
        _parentRule = CanEnterParent;
        _service.AddMoveRule(_slotRule);
        _service.AddMoveRule(_parentRule);
        _service.Changed += Refresh;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].result == null) continue;

            entries[i].result.PreviewWhenDemolished = showPreview;

            _lastContains[i] = ContainsFile(entries[i].file);
            entries[i].result.SetBuilt(_lastContains[i]);
        }
    }

    private void OnDestroy()
    {
        Slots.Remove(this);

        if (_service == null) return;

        _service.Changed -= Refresh;
        _service.RemoveMoveRule(_slotRule);
        _service.RemoveMoveRule(_parentRule);
    }

    private void Refresh()
    {
        for (int i = 0; i < entries.Length; i++)
        {
            var entry = entries[i];
            if (entry.result == null) continue;

            bool contains = ContainsFile(entry.file);
            if (contains == _lastContains[i]) continue;

            _lastContains[i] = contains;
            entry.result.SetBuilt(contains);
        }
    }

    private bool ContainsFile(FileDefineSO file)
    {
        foreach (var node in _service.GetChildren(slotFolderId))
        {
            if (!node.IsFolder && FileDefineSO.IsSameKind(GetDefine(node.Id), file)) return true;
        }
        return false;
    }

    #region Mirror

    private void BuildMirrorEntries()
    {
        if (_mirrorBuilt || mirrorOf == null || mirrorOf == this) return;
        _mirrorBuilt = true;

        float axisX  = mirrorAxis != null ? mirrorAxis.position.x : transform.position.x;
        var   result = new List<SlotEntry>(entries);

        foreach (var source in mirrorOf.entries)
        {
            if (source.result == null) continue;

            var original = source.result.gameObject;
            var clone    = Instantiate(original, original.transform.parent);
            clone.name   = $"{original.name} (Mirror)";

            var t   = clone.transform;
            var pos = original.transform.position;
            t.position = new Vector3(2f * axisX - pos.x, pos.y, pos.z);

            var scale = original.transform.localScale;
            t.localScale = new Vector3(-scale.x, scale.y, scale.z);

            result.Add(new SlotEntry { file = source.file, result = clone.GetComponent<BuildingConstruction>() });
        }

        entries = result.ToArray();
    }

    #endregion

    #region Move Rules

    private bool CanEnterSlot(FileNode file, string targetFolderId)
    {
        if (targetFolderId != slotFolderId) return true;

        if (!TryGetEntry(GetDefine(file.Id), out var entry))
        {
            return false;
        }

        return !IsBlocked(entry);
    }

    private bool CanEnterParent(FileNode file, string targetFolderId)
    {
        if (_parentFolderId == null || _parentFolderId == FileSystemService.RootId) return true;

        return targetFolderId != _parentFolderId;
    }

    private bool IsBlocked(SlotEntry entry)
    {
        if (entry.result == null || blockingLayers.value == 0) return false;
        if (entry.result.IsBuilt) return false;
        if (!entry.result.TryGetBounds(out var bounds)) return false;

        return sung_wook.BlockerQuery.AnyActorIn(bounds.center, bounds.size, blockingLayers, entry.result.transform);
    }

    #endregion

    private bool TryGetEntry(FileDefineSO define, out SlotEntry found)
    {
        foreach (var entry in entries)
        {
            if (FileDefineSO.IsSameKind(entry.file, define))
            {
                found = entry;
                return true;
            }
        }

        if (mirrorOf != null && !_mirrorBuilt && mirrorOf.TryGetEntry(define, out found)) return true;

        found = default;
        return false;
    }

    private FileDefineSO GetDefine(string fileId)
    {
        return state.FileDefines.TryGetValue(fileId, out var define) ? define : null;
    }

    public bool Accepts(FileDefineSO file)
    {
        return TryGetEntry(file, out _);
    }

    public bool IsPlaceBlocked(FileDefineSO file)
    {
        return TryGetEntry(file, out var entry) && IsBlocked(entry);
    }

    public IEnumerable<FileDefineSO> AcceptedFiles
    {
        get
        {
            foreach (var entry in entries)
            {
                if (entry.file != null) yield return entry.file;
            }
        }
    }
}
