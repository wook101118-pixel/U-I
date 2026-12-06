using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildGroup : Buildable
{
    [SerializeField] private bool  shuffle            = true;
    [SerializeField] private float minDelay           = 0.1f;
    [SerializeField] private float maxDelay           = 0.35f;
    [SerializeField] private bool  skipFirstAnimation = true;

    private readonly List<Transform> _elements = new();
    private Coroutine _routine;
    private bool      _built;
    private bool      _hasState;
    private bool      _preview;

    public override bool IsBuilt => _built;
    public bool IsAnimating      => _routine != null;

    public override bool PreviewWhenDemolished
    {
        get => _preview;
        set
        {
            _preview = value;
            foreach (var element in CollectElements())
            {
                if (element.TryGetComponent(out Buildable buildable)) buildable.PreviewWhenDemolished = value;
            }
        }
    }

    public override void SetBuilt(bool built)
    {
        bool immediate = skipFirstAnimation && !_hasState;

        _hasState = true;
        _built    = built;

        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }

        if (immediate || !isActiveAndEnabled)
        {
            foreach (var element in CollectElements()) Apply(element, built);
            return;
        }

        _routine = StartCoroutine(Sequence(built));
    }

    public override bool TryGetBounds(out Bounds bounds)
    {
        bounds = default;
        return false;
    }

    private void OnDisable()
    {
        if (_routine == null) return;

        _routine = null;
        foreach (var element in CollectElements()) Apply(element, _built);
    }

    private IEnumerator Sequence(bool built)
    {
        var order = new List<Transform>(CollectElements());
        if (shuffle) Shuffle(order);

        bool first = true;

        foreach (var element in order)
        {
            if (IsElementBuilt(element) == built) continue;

            if (!first) yield return new WaitForSeconds(Random.Range(minDelay, Mathf.Max(minDelay, maxDelay)));

            first = false;
            Apply(element, built);
        }

        _routine = null;
    }

    private List<Transform> CollectElements()
    {
        _elements.Clear();
        foreach (Transform child in transform) _elements.Add(child);
        return _elements;
    }

    private static bool IsElementBuilt(Transform element)
    {
        return element.TryGetComponent(out Buildable buildable) ? buildable.IsBuilt : element.gameObject.activeSelf;
    }

    private static void Apply(Transform element, bool built)
    {
        if (element.TryGetComponent(out Buildable buildable)) buildable.SetBuilt(built);
        else                                                  element.gameObject.SetActive(built);
    }

    private static void Shuffle(List<Transform> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
