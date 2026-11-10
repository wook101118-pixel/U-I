using UnityEngine;

namespace sung_wook.Scene
{
    public class IntroSceneController : MonoBehaviour
    {
        public void GameStartEvent()
        {
            SceneLoader.Instance.LoadScene(SceneNames.GameStage_00);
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
