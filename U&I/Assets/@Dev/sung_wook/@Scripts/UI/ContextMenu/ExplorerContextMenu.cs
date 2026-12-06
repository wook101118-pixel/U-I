using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ExplorerContextMenu : MonoBehaviour
{
    public readonly struct Option
    {
        public readonly string Label;
        public readonly bool   Enabled;
        public readonly Action Action;

        public Option(string label, bool enabled, Action action)
        {
            Label   = label;
            Enabled = enabled;
            Action  = action;
        }
    }

    [SerializeField] private RectTransform       panel;
    [SerializeField] private RectTransform       itemParent;
    [SerializeField] private ContextMenuItemView itemTemplate;
    [SerializeField] private Button              blocker;
    [SerializeField] private float               itemHeight = 32f;
    [SerializeField] private float               padding    = 4f;

    private readonly List<ContextMenuItemView> _items = new();
    private RectTransform _canvasRect;

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        _canvasRect = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        if (itemTemplate != null) itemTemplate.gameObject.SetActive(false);
        if (blocker != null) blocker.onClick.AddListener(Hide);
    }

    public void Show(Vector2 screenPosition, IReadOnlyList<Option> options)
    {
        if (options == null || options.Count == 0)
        {
            Hide();
            return;
        }

        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        foreach (var item in _items) Destroy(item.gameObject);
        _items.Clear();

        for (int i = 0; i < options.Count; i++)
        {
            var option = options[i];
            var item   = Instantiate(itemTemplate, itemParent);
            item.gameObject.SetActive(true);

            var rect = (RectTransform)item.transform;
            rect.anchoredPosition = new Vector2(0f, -padding - i * itemHeight);
            item.Setup(option.Label, option.Enabled, () =>
            {
                Hide();
                option.Action?.Invoke();
            });
            _items.Add(item);
        }

        panel.sizeDelta = new Vector2(panel.sizeDelta.x, padding * 2f + options.Count * itemHeight);

        var canvas = _canvasRect.GetComponent<Canvas>();
        var cam    = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(_canvasRect, screenPosition, cam, out Vector3 world))
        {
            Vector3 size = UIBounds.GetWorldSize(panel);
            Vector3 pivotOffset = panel.position - UIBounds.GetWorldCenter(panel);
            panel.position = world + new Vector3(size.x * 0.5f, -size.y * 0.5f, 0f) + pivotOffset;
            panel.position += UIBounds.GetWorldFix(panel, _canvasRect);
        }
    }

    public void Hide()
    {
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        SoundUIManager.UseEscape();
        Hide();
    }
}
