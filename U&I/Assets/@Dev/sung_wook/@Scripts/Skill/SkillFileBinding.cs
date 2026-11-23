using System;
using UnityEngine;

public class SkillFileBinding : MonoBehaviour
{
    [Serializable]
    private struct Entry
    {
        public SkillType               skill;
        public FileDefineSO            file;
    }

    [SerializeField]
    private FileSystemState            state;
    [SerializeField] 
    private string                     skillFolderId = "skill";
    [SerializeField] 
    private Entry[]                    entries       = Array.Empty<Entry>();

    private static SkillFileBinding    instance;

    private FileSystemService          service;
    private FileSystemService.MoveRule folderRule;
    private bool[]                     enabledStates;
    private bool                       ready;

    public static event Action<SkillType, bool> SkillChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance     = null;
        SkillChanged = null;
    }

    public static bool IsEnabled(SkillType skill)
    {
        if (instance == null || !instance.ready)
        {
            return true;
        }

        for (int i = 0; i < instance.entries.Length; i++)
        {
            if (instance.entries[i].skill == skill)
            {
                return instance.enabledStates[i];
            }
        }

        return true;
    }

    public static bool IsSkillFolder(string folderId)
    {
        return instance != null && instance.ready && instance.skillFolderId == folderId;
    }

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        enabledStates = new bool[entries.Length];

        if (state == null || !state.IsInitialized)
        {
            enabled = false;
            return;
        }
        
        if (!state.Service.TryGetNode(skillFolderId, out var folder) || !folder.IsFolder)
        {
            ready = true;
            return;
        }

        service = state.Service;
        
        for (int i = 0; i < entries.Length; i++)
        {
            enabledStates[i] = ContainsSkillFile(entries[i].file);
        }

        folderRule = CanEnterSkillFolder;
        service.AddMoveRule(folderRule);
        service.Changed += Refresh;
        ready = true;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
        if (service == null) return;

        service.Changed -= Refresh;
        service.RemoveMoveRule(folderRule);
    }

    private void Refresh()
    {
        for (int i = 0; i < entries.Length; i++)
        {
            bool on = ContainsSkillFile(entries[i].file);
            if (on == enabledStates[i]) continue;

            enabledStates[i] = on;
            sung_wook.ExplorerTooltip.Notify(on
                ? ExplorerMessages.SkillOn(entries[i].skill.ToString())
                : ExplorerMessages.SkillOff(entries[i].skill.ToString()));
            SkillChanged?.Invoke(entries[i].skill, on);
        }
    }

    private bool ContainsSkillFile(FileDefineSO file)
    {
        if (file == null) return true;

        foreach (var node in service.GetChildren(skillFolderId))
        {
            if (node.IsFolder || !state.IsUsable(node.Id)) continue;
            if (state.FileDefines.TryGetValue(node.Id, out var define) && FileDefineSO.IsSameKind(define, file)) return true;
        }

        return false;
    }

    private bool CanEnterSkillFolder(FileNode file, string targetFolderId)
    {
        if (targetFolderId != skillFolderId) return true;

        return state.FileDefines.TryGetValue(file.Id, out var define) && IsSkillFile(define);
    }

    private bool IsSkillFile(FileDefineSO define)
    {
        foreach (var entry in entries)
        {
            if (FileDefineSO.IsSameKind(entry.file, define)) return true;
        }

        return false;
    }
}
