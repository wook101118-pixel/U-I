using System.Collections;
using UnityEngine;
using System.Collections.Generic;

namespace sung_wook.UI
{
    public class LoadingDotGroup : MonoBehaviour
    {
        public List<LoadingDotElement> dotList = new();
        [SerializeField]
        private float duration = 0.5f;

        private int dotIndex;
        private Coroutine loadingCoroutine;

        private void OnEnable()
        {
            loadingCoroutine = StartCoroutine(Loading());
        }

        private void OnDisable()
        {
            if (loadingCoroutine != null) StopCoroutine(loadingCoroutine);
            loadingCoroutine = null;
        }

        private IEnumerator Loading()
        {
            dotIndex = 0;
            HideAll();

            while (true)
            {
                if (dotIndex >= dotList.Count)
                {
                    dotIndex = 0;
                    HideAll();
                }
                else
                {
                    dotList[dotIndex].Show();
                    dotIndex++;
                }

                yield return new WaitForSeconds(duration);
            }
        }

        private void HideAll()
        {
            foreach (var dot in dotList) dot.Hide();
        }
    }
}