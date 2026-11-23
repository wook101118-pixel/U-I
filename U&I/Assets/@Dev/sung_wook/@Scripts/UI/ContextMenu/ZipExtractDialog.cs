using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ZipExtractDialog : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private float       fadeTime = 0.12f;

    [Header("Setup Page")]
    [SerializeField] private GameObject  setupPage;
    [SerializeField] private TMP_Text    pathText;
    [SerializeField] private TMP_Text    messageText;
    [SerializeField] private Button      extractButton;
    [SerializeField] private Button      cancelButton;
    [SerializeField] private Button      closeButton;

    [Header("Progress Page")]
    [SerializeField] private GameObject  progressPage;
    [SerializeField] private TMP_Text    progressTitle;
    [SerializeField] private TMP_Text    progressDetail;
    [SerializeField] private TMP_Text    progressPercent;
    [SerializeField] private Image       progressFill;
    [SerializeField] private float       secondsPerItem = 0.35f;

    private FileSystemState _state;
    private string          _zipId;
    private float           _targetAlpha;
    private Coroutine       _progress;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (extractButton != null) extractButton.onClick.AddListener(StartExtract);
        if (cancelButton != null)  cancelButton.onClick.AddListener(Close);
        if (closeButton != null)   closeButton.onClick.AddListener(Close);
    }

    public void Show(FileSystemState state, string zipId)
    {
        _state = state;
        _zipId = zipId;
        IsOpen = true;

        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        if (setupPage != null)    setupPage.SetActive(true);
        if (progressPage != null) progressPage.SetActive(false);
        if (pathText != null)     pathText.text = BuildFolderPath();
        if (messageText != null)  messageText.text = string.Empty;
        if (extractButton != null) extractButton.interactable = true;

        if (group != null)
        {
            group.alpha          = 0f;
            group.interactable   = true;
            group.blocksRaycasts = true;
        }
        _targetAlpha = 1f;
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        _targetAlpha = 0f;

        if (_progress != null) StopCoroutine(_progress);
        _progress = null;

        if (group != null)
        {
            group.interactable   = false;
            group.blocksRaycasts = false;
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (_progress != null) StopCoroutine(_progress);
        _progress = null;
        IsOpen    = false;
        if (group != null) group.alpha = 0f;
    }

    private void Update()
    {
        if (IsOpen && _progress == null && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }

        if (group == null) return;

        float step = fadeTime > 0f ? Time.unscaledDeltaTime / fadeTime : 1f;
        group.alpha = Mathf.MoveTowards(group.alpha, _targetAlpha, step);

        if (!IsOpen && group.alpha <= 0f) gameObject.SetActive(false);
    }

    private void StartExtract()
    {
        if (_state == null || _progress != null) return;

        string reason = _state.GetExtractBlockReason(_zipId);
        if (!string.IsNullOrEmpty(reason))
        {
            if (messageText != null) messageText.text = reason;
            return;
        }

        _progress = StartCoroutine(Progress());
    }

    private IEnumerator Progress()
    {
        var service  = _state.Service;
        int count    = _state.GetZipContents(_zipId).Count;
        string zip   = service.TryGetNode(_zipId, out var zipNode) ? zipNode.Name : _zipId;
        string folder = zipNode != null && service.TryGetNode(zipNode.ParentId, out var parent) && parent.ParentId != null
            ? parent.Name
            : "Users";

        if (setupPage != null)    setupPage.SetActive(false);
        if (progressPage != null) progressPage.SetActive(true);
        if (progressTitle != null)  progressTitle.text  = $"{count}개 항목 압축 푸는 중";
        if (progressDetail != null) progressDetail.text = $"{zip}에서 {folder}(으)로";

        float duration = Mathf.Max(0.3f, count * secondsPerItem);
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            SetProgress(t / duration);
            yield return null;
        }
        SetProgress(1f);

        bool extracted = _state.ExtractZip(_zipId);
        _progress = null;

        if (!extracted)
        {
            if (setupPage != null)    setupPage.SetActive(true);
            if (progressPage != null) progressPage.SetActive(false);
            if (messageText != null)  messageText.text = _state.GetExtractBlockReason(_zipId);
            yield break;
        }

        yield return new WaitForSecondsRealtime(0.15f);
        Close();
    }

    private void SetProgress(float value)
    {
        value = Mathf.Clamp01(value);
        if (progressFill != null)    progressFill.fillAmount = value;
        if (progressPercent != null) progressPercent.text    = $"{Mathf.FloorToInt(value * 100f)}% 완료";
    }

    private string BuildFolderPath()
    {
        var service = _state != null ? _state.Service : null;
        if (service == null || !service.TryGetNode(_zipId, out var zip)) return "C:\\Users";

        var names = new List<string>();
        string id = zip.ParentId;
        while (id != null && service.TryGetNode(id, out var node) && node.ParentId != null)
        {
            names.Insert(0, node.Name);
            id = node.ParentId;
        }

        return names.Count > 0 ? "C:\\Users\\" + string.Join("\\", names) : "C:\\Users";
    }
}
