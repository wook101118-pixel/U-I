using sung_wook.Scene;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace sung_wook.UI
{
    public class SaveSlotPanel : MonoBehaviour, IPointerDownHandler
    {
        private const float     OutsideRaycastPadding = 4000f;

        [SerializeField]
        private SaveSlot[]      slots;

        private RectTransform   rectTransform;
        private bool            isLoading;

        private void Awake()
        {
            rectTransform = (RectTransform)transform;
            GetComponent<Image>().raycastPadding = Vector4.one * -OutsideRaycastPadding;

            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].Bind(this, i);
            }
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                SoundUIManager.UseEscape();
                Close();
            }
        }

        public void Open()
        {
            gameObject.SetActive(true);
        }

        public void Close()
        {
            if (isLoading) return;

            gameObject.SetActive(false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(rectTransform, eventData.position, eventData.pressEventCamera)) return;

            Close();
        }

        public void SelectSlot(int index)
        {
            if (isLoading) return;

            isLoading = true;

            string firstStage = Define.SceneNames.GameStage_00.ToString();
            bool hasSave = DataManager.Instance.TryLoadSlot(index, out _);
            GameData data = DataManager.Instance.SelectSlot(index, firstStage);
            bool canLoad = Application.CanStreamedLevelBeLoaded(data.lastStageScene);
            string stage = canLoad ? data.lastStageScene : firstStage;

            SceneLoadManager.Instance.LoadScene(hasSave ? stage : Define.SceneNames.CutScene.ToString());
        }

        public void DeleteSlot(int index)
        {
            if (isLoading) return;

            DataManager.Instance.DeleteSlot(index);
            Refresh();
        }

        private void Refresh()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].Refresh();
            }
        }
    }
}