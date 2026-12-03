using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace sung_wook.UI
{
    public class SaveSlot : MonoBehaviour, IPointerClickHandler, IPointerExitHandler
    {
        private const string    EmptyLabel         = "빈 슬롯";
        private const string    DeleteLabel        = "삭제";
        private const string    DeleteConfirmLabel = "정말 삭제?";

        [SerializeField]
        private TextMeshProUGUI infoText;
        [SerializeField]
        private Button          deleteButton;
        [SerializeField]
        private TextMeshProUGUI deleteText;

        private SaveSlotPanel   panel;
        private int             index;
        private bool            isConfirmingDelete;

        public void Bind(SaveSlotPanel owner, int slotIndex)
        {
            panel = owner;
            index = slotIndex;
            deleteButton.onClick.AddListener(OnClickDelete);
        }

        public void Refresh()
        {
            SetConfirmingDelete(false);

            bool hasData = DataManager.Instance.TryLoadSlot(index, out GameData data);

            infoText.text = hasData ? GetInfoLabel(data) : EmptyLabel;
            deleteButton.gameObject.SetActive(hasData);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;

            panel.SelectSlot(index);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetConfirmingDelete(false);
        }

        private void OnClickDelete()
        {
            if (!isConfirmingDelete)
            {
                SetConfirmingDelete(true);
                return;
            }

            panel.DeleteSlot(index);
        }

        private void SetConfirmingDelete(bool value)
        {
            isConfirmingDelete = value;
            deleteText.text = value ? DeleteConfirmLabel : DeleteLabel;
        }

        private static string GetInfoLabel(GameData data)
        {
            int stage = DataManager.GetStageNumber(data.lastStageScene);
            string stageLabel = stage > 0 ? $"STAGE {stage:00}" : data.lastStageScene;

            return $"{stageLabel}\n{GetPlayTimeLabel(data.playTime)}";
        }

        private static string GetPlayTimeLabel(float seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(Mathf.Max(0f, seconds));

            return time.TotalHours >= 1d
                ? $"{(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}"
                : $"{time.Minutes:00}:{time.Seconds:00}";
        }
    }
}
