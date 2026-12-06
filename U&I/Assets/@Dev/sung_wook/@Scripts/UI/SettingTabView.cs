using UnityEngine;
using UnityEngine.UI;

namespace sung_wook.UI
{
    public class SettingTabView : MonoBehaviour
    {
        public const int GameTab = 0;

        [SerializeField] private Button[]     tabs;
        [SerializeField] private Sprite[]     normalSprites;
        [SerializeField] private Sprite[]     selectedSprites;
        [SerializeField] private GameObject[] pages;
        [SerializeField] private int          defaultTab = 1;

        public int Current { get; private set; } = -1;

        private void Awake()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                tabs[i].onClick.AddListener(() => Select(index));
            }
        }

        private void OnEnable()
        {
            Select(defaultTab);
        }

        public void Select(int index)
        {
            if (index < 0 || index >= tabs.Length || !tabs[index].gameObject.activeSelf) return;

            Current = index;

            for (int i = 0; i < tabs.Length; i++)
            {
                bool selected = i == index;

                if (i < pages.Length && pages[i] != null) pages[i].SetActive(selected);
                if (tabs[i].image != null) tabs[i].image.sprite = selected ? selectedSprites[i] : normalSprites[i];
            }
        }

        public void SetTabAvailable(int index, bool available)
        {
            if (index < 0 || index >= tabs.Length) return;

            tabs[index].gameObject.SetActive(available);
            if (!available && Current == index) Select(defaultTab);
        }
    }
}
