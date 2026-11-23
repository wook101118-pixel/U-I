using UnityEngine;

namespace sung_wook
{
    public class Bridge : MonoBehaviour
    {
        [SerializeField] private GameObject bridgeObject;
        [SerializeField] private GameObject previewObject;

        private BuildingConstruction construction;

        private void Awake()
        {
            if (bridgeObject != null)
            {
                construction = bridgeObject.GetComponent<BuildingConstruction>();
            }

            if (construction != null)
            {
                construction.BuildStarted += HidePreview;
                construction.Built        += HidePreview;
                construction.Demolished   += ShowPreview;
            }
        }

        private void OnDestroy()
        {
            if (construction != null)
            {
                construction.BuildStarted -= HidePreview;
                construction.Built        -= HidePreview;
                construction.Demolished   -= ShowPreview;
            }
        }

        public void SetActiveBridge(bool isActive)
        {
            if (construction == null)
            {
                bridgeObject.SetActive(isActive);
                previewObject.SetActive(!isActive);
                return;
            }

            construction.SetBuilt(isActive);
        }

        private void HidePreview()
        {
            if (previewObject != null) previewObject.SetActive(false);
        }

        private void ShowPreview()
        {
            if (previewObject != null) previewObject.SetActive(true);
        }
    }
}
