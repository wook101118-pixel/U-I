using sung_wook;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StageController : MonoBehaviour
{
    [SerializeField]
    private string          nextScenePath;
    [SerializeField]
    private PortalSuction   portal;
    [SerializeField]
    private float           restartHoldTime = 1f;
    [SerializeField]
    private float           fadeTime = 0.5f;

    private Player          player;
    private bool            isLoading;
    private float           restartHeld;

    public bool             CanRestart      => !isLoading;
    public float            RestartProgress => restartHoldTime > 0f ? Mathf.Clamp01(restartHeld / restartHoldTime) : 0f;

    private void Start()
    {
        SoundManager.Instance.PlayBGM((int)BgmId.Stage);

        if (DataManager.HasInstance)
        {
            DataManager.Instance.RecordStageEntered(SceneManager.GetActiveScene().name);
        }

        if (portal == null)
        {
            portal = FindFirstObjectByType<PortalSuction>();
        }

        if (portal != null)
        {
            portal.OnAbsorbed.AddListener(LoadNextStage);
        }

        player = FindFirstObjectByType<Player>();

        if (player != null)
        {
            player.DeathFinished += Restart;
        }
    }

    private void OnDestroy()
    {
        if (portal != null)
        {
            portal.OnAbsorbed.RemoveListener(LoadNextStage);
        }

        if (player != null)
        {
            player.DeathFinished -= Restart;
        }
    }

    private void Update()
    {
        if (isLoading) return;

        if (SoundUIManager.IsPaused)
        {
            restartHeld = 0f;
            return;
        }

        bool held = Keyboard.current != null && Keyboard.current.rKey.isPressed;
        restartHeld = held ? restartHeld + Time.unscaledDeltaTime : 0f;

        if (held && restartHeld >= restartHoldTime)
        {
            Restart();
        }
    }

    public void Restart()
    {
        Load(SceneManager.GetActiveScene().path);
    }

    public void LoadNextStage()
    {
        if (DataManager.HasInstance)
        {
            DataManager.Instance.RecordStageCleared(SceneManager.GetActiveScene().name);
        }

        if (string.IsNullOrEmpty(nextScenePath))
        {
            ShowEnding();
            return;
        }

        Load(nextScenePath);
    }

    private void ShowEnding()
    {
        var ending = FindFirstObjectByType<GameEndScreen>();

        if (ending == null)
        {
            Debug.Log("마지막 스테이지를 클리어했습니다.");
            return;
        }

        isLoading = true;

        bool  hasSlot  = DataManager.HasInstance && DataManager.Instance.HasCurrentSlot;
        float playTime = hasSlot ? DataManager.Instance.PlayTime : Time.unscaledTime;

        ending.Show(playTime);
    }

    private void Load(string scenePath)
    {
        if (isLoading)
        {
            return;
        }

        isLoading = true;
        SceneFade.Load(scenePath, fadeTime);
    }
}
