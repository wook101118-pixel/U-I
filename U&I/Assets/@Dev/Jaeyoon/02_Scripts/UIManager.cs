using System.Collections.Generic;
using sung_wook.Scene;
using sung_wook.UI;
using sung_wook.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundUIManager : MonoSingleton<SoundUIManager>
{
    [SerializeField] private GameObject SoundUI;
    [SerializeField] private Slider MasterSlider;
    [SerializeField] private Slider BGMSlider;
    [SerializeField] private Slider SFXSlider;
    [SerializeField] private GameObject TitleUI;
    [SerializeField] private GameObject StagUI;

    private static int escapeUsedFrame = -1;

    private readonly List<PlayerInput> pausedInputs = new List<PlayerInput>();

    private bool leaving;

    public static bool IsPaused => HasInstance && Instance.IsOpen;

    public bool IsOpen { get; private set; }

    protected override bool Persistent => false;

    public static void UseEscape()
    {
        escapeUsedFrame = Time.frameCount;
    }

    private void Start()
    {
        SyncSliders();
        MasterSlider.onValueChanged.AddListener(value => SoundManager.Instance.SetMasterVolume(value));
        BGMSlider.onValueChanged.AddListener(value => SoundManager.Instance.SetBGMVolume(value));
        SFXSlider.onValueChanged.AddListener(value => SoundManager.Instance.SetSFXVolume(value));

        SettingTabView tabView = SoundUI != null ? SoundUI.GetComponentInChildren<SettingTabView>(true) : null;
        if (tabView != null) tabView.SetTabAvailable(SettingTabView.GameTab, TitleUI != null);

        Hide(SoundUI);
        Hide(TitleUI);
        Hide(StagUI);
    }

    private void SyncSliders()
    {
        MasterSlider.SetValueWithoutNotify(SoundManager.Instance._MasterVol);
        BGMSlider.SetValueWithoutNotify(SoundManager.Instance._BackVol);
        SFXSlider.SetValueWithoutNotify(SoundManager.Instance._FXVol);
    }

    private void LateUpdate()
    {
        if (leaving) return;
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (escapeUsedFrame == Time.frameCount) return;

        if (!IsOpen)
        {
            ShowUI();
        }
        else if (TitleUI != null && TitleUI.activeSelf)
        {
            No();
        }
        else
        {
            CloseUI();
        }
    }

    protected override void OnDestroy()
    {
        if (IsOpen)
        {
            Time.timeScale = 1f;
            BlockPlayerInput(false);
        }

        base.OnDestroy();
    }

    public void ShowUI()
    {
        if (IsOpen) return;

        SoundManager.Instance.PlaySFX(11);
        IsOpen = true;
        Time.timeScale = 0f;
        BlockPlayerInput(true);

        SyncSliders();
        SoundUI.SetActive(true);
    }

    public void Title()
    {
        if (TitleUI != null) TitleUI.SetActive(true);
    }

    public void CloseUI()
    {
        SoundManager.Instance.PlaySFX(4);
        IsOpen = false;
        Time.timeScale = 1f;
        BlockPlayerInput(false);
        Hide(TitleUI);
        Hide(SoundUI);
        Hide(StagUI);
    }

    public void Yes()
    {
        leaving = true;
        IsOpen = false;
        Time.timeScale = 1f;
        Hide(TitleUI);
        Hide(SoundUI);
        Hide(StagUI);

        if (SceneLoadManager.HasInstance)
            SceneLoadManager.Instance.LoadScene("Intro");
        else
            SceneManager.LoadScene("Intro");
    }

    public void No()
    {
        Hide(TitleUI);
    }

    private void BlockPlayerInput(bool block)
    {
        if (!block)
        {
            foreach (PlayerInput input in pausedInputs)
            {
                if (input != null) input.ActivateInput();
            }

            pausedInputs.Clear();
            return;
        }

        foreach (PlayerInput input in FindObjectsByType<PlayerInput>(FindObjectsSortMode.None))
        {
            if (!input.inputIsActive) continue;

            input.DeactivateInput();
            pausedInputs.Add(input);
        }
    }

    private static void Hide(GameObject ui)
    {
        if (ui != null) ui.SetActive(false);
    }
}
