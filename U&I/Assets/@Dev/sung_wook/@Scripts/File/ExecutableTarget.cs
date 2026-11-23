using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ExecutableTarget : MonoBehaviour
{
    [SerializeField] private FileDefineSO file;
    [SerializeField] private UnityEvent   onExecuted = new();

    private static readonly List<ExecutableTarget> Targets = new();

    private void OnEnable()
    {
        Targets.Add(this);
    }

    private void OnDisable()
    {
        Targets.Remove(this);
    } 

    public static int Run(FileDefineSO define)
    {
        if (define == null) return 0;

        int count = 0;
        foreach (var target in Targets.ToArray())
        {
            if (target == null || !FileDefineSO.IsSameKind(target.file, define)) continue;

            target.onExecuted.Invoke();
            count++;
        }
        return count;
    }
}
