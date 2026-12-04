using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace sung_wook
{
    public class UIClickSound : MonoBehaviour
    {
        private readonly List<RaycastResult> results = new();

        private void Update()
        {
            if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

            var eventSystem = EventSystem.current;
            if (eventSystem == null) return;

            var pointer = new PointerEventData(eventSystem) { position = Mouse.current.position.ReadValue() };

            results.Clear();
            eventSystem.RaycastAll(pointer, results);
            if (results.Count == 0) return;

            var target = ExecuteEvents.GetEventHandler<IPointerClickHandler>(results[0].gameObject);
            if (target == null) return;

            if (target.TryGetComponent(out Selectable selectable) && !selectable.IsInteractable()) return;

            SoundManager.Instance.PlaySFX((int)SfxId.UIClick);
        }
    }
}
