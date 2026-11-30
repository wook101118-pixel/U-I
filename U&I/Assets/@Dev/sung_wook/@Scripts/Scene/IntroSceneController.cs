using UnityEngine;

namespace sung_wook.Scene
{
    public class IntroSceneController : MonoBehaviour
    {
        public void GameStartEvent()
        {
            SceneLoadManager.Instance.LoadScene(Define.SceneNames.GameStage_01);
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
