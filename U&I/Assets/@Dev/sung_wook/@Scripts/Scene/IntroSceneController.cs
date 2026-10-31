using UnityEngine;

namespace sung_wook.Scene
{
    public class IntroSceneController : MonoBehaviour
    {
        public void GameStartEvent()
        {
            SceneLoader.Instance.LoadScene(SceneNames.Dev_Lobby);
        }

        public void GameExitEvent()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }   
}
