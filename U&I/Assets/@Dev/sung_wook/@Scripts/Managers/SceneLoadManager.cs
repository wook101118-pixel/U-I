using UnityEngine;
using System.Collections;
using sung_wook.Utils;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace sung_wook.Scene
{
    public class SceneLoadManager : MonoSingleton<SceneLoadManager>
    {
        [SerializeField]
        private GameObject       loadingScreen;
        [SerializeField]
        private Image            loadingBackground;
        [SerializeField]
        private Sprite[]         loadingSprites;
        [SerializeField]
        private Slider           loadingProgress;
        //[SerializeField]
        //private TextMeshProUGUI  textProgress;
        [SerializeField]
        private float            fadeTime = 0.5f;

        private WaitForSeconds   waitChangeDelay;

        protected override void Awake()
        {
            base.Awake();
            var managers = FindObjectsByType<SceneLoadManager>(FindObjectsSortMode.None);
             
            if  (managers.Length <= 1)
            {
                waitChangeDelay = new WaitForSeconds(0.5f);
            }
        }

        public void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        public void LoadScene(Define.SceneNames sceneName)
        {
            LoadScene(sceneName.ToString());
        }

        private IEnumerator LoadSceneAsync(string sceneName)
        {
            FadeManager fade = FadeManager.Instance;
            yield return fade.FadeOutMathod(fadeTime);

            int index = Random.Range(0, loadingSprites.Length);
            loadingBackground.sprite = loadingSprites[index];
            loadingProgress.value = 0f;
            loadingScreen.SetActive(true);

            yield return fade.FadeInMathod(fadeTime);

            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
            asyncOperation.allowSceneActivation = false; 
            float percent = 0f;
            float loadingTime = 2.5f;
            
            while (percent < 1f)
            {
                percent += Time.deltaTime / loadingTime;
                loadingProgress.value = percent;
                //textProgress.text = $"{Mathf.RoundToInt(percent * 100)}%";
                
                yield return null;
            }
            
            while (asyncOperation.progress < 0.9f)
            {
                yield return null;
            }
            
            yield return waitChangeDelay;
            yield return fade.FadeOutMathod(fadeTime);
            
            asyncOperation.allowSceneActivation = true;
            
            while (!asyncOperation.isDone)
            {
                yield return null;
            }

            loadingScreen.SetActive(false);
            yield return fade.FadeInMathod(fadeTime);
        }
    }   
}
