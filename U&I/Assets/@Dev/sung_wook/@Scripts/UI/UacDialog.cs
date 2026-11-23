using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UacDialog : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text    appNameText;
    [SerializeField] private Image       appIcon;
    [SerializeField] private Button      yesButton;
    [SerializeField] private Button      noButton;
    [SerializeField] private float       fadeTime = 0.12f;

    private Action<bool> _onResult;
    private float        _targetAlpha;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (yesButton != null) yesButton.onClick.AddListener(() => Close(true));
        if (noButton != null)  noButton.onClick.AddListener(() => Close(false));
    }

    public void Show(string appName, Sprite icon, Action<bool> onResult)
    {
        _onResult = onResult;
        IsOpen    = true;

        if (appNameText != null) appNameText.text = appName;
        if (appIcon != null)
        {
            appIcon.sprite  = icon;
            appIcon.enabled = icon != null;
        }

        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        if (group != null)
        {
            group.alpha          = 0f;
            group.interactable   = true;
            group.blocksRaycasts = true;
        }
        _targetAlpha = 1f;
    }

    public void Close(bool accepted)
    {
        if (!IsOpen) return;

        IsOpen = false;
        _targetAlpha = 0f;

        if (group != null)
        {
            group.interactable   = false;
            group.blocksRaycasts = false;
        }

        var callback = _onResult;
        _onResult = null;
        callback?.Invoke(accepted);

        if (group == null) gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (!IsOpen) return;

        IsOpen       = false;
        _targetAlpha = 0f;
        if (group != null) group.alpha = 0f;

        var callback = _onResult;
        _onResult = null;
        callback?.Invoke(false);
    }

    private void Update()
    {
        if (IsOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close(false);
        }

        if (group == null) return;

        float step = fadeTime > 0f ? Time.unscaledDeltaTime / fadeTime : 1f;
        group.alpha = Mathf.MoveTowards(group.alpha, _targetAlpha, step);

        if (!IsOpen && group.alpha <= 0f) gameObject.SetActive(false);
    }
}
