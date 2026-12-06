using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace sung_wook
{
    public static class SceneFade
    {
        public static void Load(string scenePath, float fadeTime)
        {
            FadeManager fade = FadeManager.Instance;
            fade.StartCoroutine(LoadRoutine(fade, scenePath, fadeTime));
        }

        private static IEnumerator LoadRoutine(FadeManager fade, string scenePath, float fadeTime)
        {
            yield return fade.FadeOutMathod(fadeTime);

            yield return LoadAsync(scenePath);

            yield return fade.FadeInMathod(fadeTime);
        }

        private static AsyncOperation LoadAsync(string scene)
        {
            if (!scene.EndsWith(".unity")) return SceneManager.LoadSceneAsync(scene);

#if UNITY_EDITOR
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                scene, new LoadSceneParameters(LoadSceneMode.Single));
#else
            return SceneManager.LoadSceneAsync(System.IO.Path.GetFileNameWithoutExtension(scene));
#endif
        }
    }
}
