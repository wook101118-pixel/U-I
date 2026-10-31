using sung_wook.Utils;
using UnityEngine.SceneManagement;

namespace sung_wook
{
    public class SceneTransitionManager : MonoSingleton<SceneTransitionManager>
    {
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}