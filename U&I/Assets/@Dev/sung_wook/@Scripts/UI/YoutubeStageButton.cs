using System;
using UnityEngine.EventSystems;


namespace sung_wook
{
    public class YoutubeStageButton : buttonBase
    {
        // button
        // tooltipUI

        protected override void Awake()
        {
            base.Awake();
        }

        private void OnEnable()
        {
            button.onClick.AddListener(() => SceneTransitionManager.Instance.LoadScene("YoutubeStage"));
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
        }
    }
}