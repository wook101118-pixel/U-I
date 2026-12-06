using System.Collections.Generic;
using UnityEngine;

public class BreadcrumbPath : MonoBehaviour
{
    [SerializeField]
    private FileBrowserController                          browser;
    [SerializeField]
    private BreadcrumbSegment                           segmentPrefab;
    [SerializeField] 
    private string                                                     separator = ">";

    private readonly List<BreadcrumbSegment> _spawned = new();

    public void SetPath(IReadOnlyList<(string folderId, string label)> segments)
    {
        foreach (var s in _spawned)
        {
            if (s != null)
            {
                Destroy(s.gameObject);
            }
        }
        _spawned.Clear();

        if (segmentPrefab == null) return;

        for (int i = 0; i < segments.Count; i++)
        {
            if (i > 0)
            {
                var sep = Instantiate(segmentPrefab, transform);
                sep.name = "Separator";
                sep.SetSeparator(separator);
                _spawned.Add(sep);
            }

            var seg = Instantiate(segmentPrefab, transform);
            seg.name = $"Segment_{segments[i].label}";
            seg.SetFolder(browser, segments[i].folderId, segments[i].label, i < segments.Count - 1);
            _spawned.Add(seg);
        }
    }
}
