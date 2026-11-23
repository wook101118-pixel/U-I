using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ContextMenuItemView : MonoBehaviour
{
    [SerializeField] private Button   button;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Color    enabledColor  = Color.black;
    [SerializeField] private Color    disabledColor = new(0.6f, 0.6f, 0.6f, 1f);

    public void Setup(string text, bool enabled, Action onClick)
    {
        if (label != null)
        {
            label.text  = text;
            label.color = enabled ? enabledColor : disabledColor;
        }

        if (button != null)
        {
            button.interactable = enabled;
            button.onClick.RemoveAllListeners();
            if (onClick != null) button.onClick.AddListener(() => onClick());
        }
    }
}
