using sung_wook.UI;
using UnityEngine;

namespace sung_wook.Scene
{
    public class IntroSceneController : MonoBehaviour
    {
        [SerializeField]
        private SaveSlotPanel saveSlotPanel;

        private void Start()
        {
            SoundManager.Instance.PlayBGM((int)BgmId.Main);
            DataManager.Instance.ReleaseSlot();
        }

        public void GameStartEvent()
        {
            saveSlotPanel.Open();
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
