using System;
using sung_wook.Scene;
using sung_wook.Utils;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SoundUIManager : MonoSingleton<SoundUIManager>
{
    [SerializeField] private GameObject SoundUI;
    [SerializeField] private Slider MasterSlider;
    [SerializeField] private Slider BGMSlider;
    [SerializeField] private Slider SFXSlider;
    [SerializeField] private GameObject TitleUI;
    [SerializeField] private GameObject StagUI;
    private bool IsOpen;

    private void Start()
    {
        SoundUI.SetActive(false);
        TitleUI.SetActive(false);
        StagUI.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!IsOpen)
            {
                ShowUI();
            }
            else
            {
                CloseUI();
            }
            
        }

        SoundManager.Instance._MasterVol = MasterSlider.value;
        SoundManager.Instance._BackVol = BGMSlider.value;
        SoundManager.Instance._FXVol = SFXSlider.value;
    }

    public void ShowUI()
    {
        SoundManager.Instance.PlaySFX(11);
        IsOpen = true;
        Time.timeScale = 0f;
        
        SoundUI.SetActive(true);
    }
    public void Title()
    {
        TitleUI.SetActive(true);
    }

    public void CloseUI()
    {
        SoundManager.Instance.PlaySFX(4);
        IsOpen = false;
        Time.timeScale = 1f;
        TitleUI.SetActive(false);
        SoundUI.SetActive(false);
        StagUI.SetActive(false);
        
        
    }
    public void Yes()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        TitleUI.SetActive(false);
        SoundUI.SetActive(false);
        StagUI.SetActive(false);
        SceneLoadManager.Instance.LoadScene("Intro");
    }

    public void No()
    {
        TitleUI.SetActive(false);
    }
}
