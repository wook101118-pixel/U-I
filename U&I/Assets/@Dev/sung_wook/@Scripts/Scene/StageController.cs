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

    private bool            isLoading;

    private void Start()
    {
        if (portal == null)
        {
            portal = FindFirstObjectByType<PortalSuction>();
        }

        if (portal != null)
        {
            portal.OnAbsorbed.AddListener(LoadNextStage);
        }
    }

    private void OnDestroy()
    {
        if (portal != null)
        {
            portal.OnAbsorbed.RemoveListener(LoadNextStage);
        }
    }

    private void Update()
    {
        if (!isLoading && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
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
        if (string.IsNullOrEmpty(nextScenePath))
        {
            Debug.Log("마지막 스테이지를 클리어했습니다.");
            return;
        }

        Load(nextScenePath);
    }

    private void Load(string scenePath)
    {
        if (isLoading)
        {
            return;
        }

        isLoading = true;

#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
            scenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(System.IO.Path.GetFileNameWithoutExtension(scenePath));
#endif
    }
}
