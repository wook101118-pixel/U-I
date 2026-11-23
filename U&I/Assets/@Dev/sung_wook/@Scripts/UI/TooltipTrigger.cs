using UnityEngine;
using UnityEngine.EventSystems;

namespace sung_wook
{
    public interface ITooltipSource
    {
        string GetTooltipText();
    }

    
    public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private string text;

        private ITooltipSource _source;

        public string Text
        {
            get => text;
            set => text = value;
        }

        private void Awake()
        {
            _source = GetComponent<ITooltipSource>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            string content = !string.IsNullOrEmpty(text) ? text : _source?.GetTooltipText();
            ExplorerTooltip.Show(content);
        }

        public void OnPointerExit(PointerEventData eventData) => ExplorerTooltip.Hide();

        private void OnDisable() => ExplorerTooltip.Hide();
    }
}
