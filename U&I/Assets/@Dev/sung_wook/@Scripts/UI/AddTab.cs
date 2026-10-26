using UnityEngine;
using UnityEngine.UI;

namespace sung_wook
{
    public class AddTab : MonoBehaviour
    {
        [SerializeField]
        private RectTransform  tabGroup;
        [SerializeField]
        private GameObject     tabPrefab;
        [SerializeField]
        private Button         addTabButton;

        private void Awake()
        {
            addTabButton.onClick.AddListener(AddTabButtonPressed);
        }

        public void AddTabButtonPressed()
        {
            GameObject tab = Instantiate(tabPrefab, tabGroup);
            tab.SetActive(true); 
        }
    }   
}
