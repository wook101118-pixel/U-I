using UnityEngine;
using System.Collections;
using sung_wook.Utils;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public enum SceneNames { Dev_Intro, Dev_Lobby}

namespace sung_wook.Scene
{
    public class SceneLoader : MonoSingleton<SceneLoader>
    {
        [SerializeField]
        private GameObject       loadingScreen;
        [SerializeField]
        private Image            loadingBackground;
        [SerializeField]
        private Sprite[]         loadingSprites;
        [SerializeField]
        private Slider           loadingProgress;
        [SerializeField]
        private TextMeshProUGUI  textProgress;

        private WaitForSeconds   waitChangeDelay;

        protected override void Awake()
        {
            base.Awake();
            var managers = FindObjectsByType<SceneLoader>(FindObjectsSortMode.None);
             
            if  (managers.Length <= 1)
            {
                waitChangeDelay = new WaitForSeconds(0.5f);
            }
        }

        public void LoadScene(string sceneName)
        {
            int index = Random.Range(0, loadingSprites.Length);
            loadingBackground.sprite = loadingSprites[index];
            loadingProgress.value = 0f;
            loadingScreen.SetActive(true);
            
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        public void LoadScene(SceneNames sceneName)
        {
            LoadScene(sceneName.ToString());
        }

        private IEnumerator LoadSceneAsync(string sceneName)
        {
            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
            asyncOperation.allowSceneActivation = false; 
            // while (asyncOperation.isDone == false)
            // {
            //     loadingProgress.value = asyncOperation.progress;
            //     textProgress.text = $"{Mathf.RoundToInt(asyncOperation.progress * 100)}%";
            //     yield return null;
            // }
            //
            float percent = 0f;
            float loadingTime = 2.5f;
            
            while (percent < 1f)
            {
                percent += Time.deltaTime / loadingTime;
                loadingProgress.value = percent;
                textProgress.text = $"{Mathf.RoundToInt(percent * 100)}%";
                
                yield return null;
            }
            
            while (asyncOperation.progress < 0.9f)
            {
                yield return null;
            }
            
            yield return waitChangeDelay;
            
            asyncOperation.allowSceneActivation = true;
            
            while (!asyncOperation.isDone)
            {
                yield return null;
            }

            loadingScreen.SetActive(false);
        }
    }   
}
