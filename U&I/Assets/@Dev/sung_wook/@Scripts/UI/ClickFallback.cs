using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public static class ClickFallback
{
    private const float MaxDistance1080 = 100f;

    public static float MaxDistance => MaxDistance1080 * Mathf.Max(1f, Screen.height / 1080f);

    public static bool TryClick(PointerEventData eventData)
    {
        if (eventData == null) return false;
        if ((eventData.position - eventData.pressPosition).magnitude > MaxDistance) return false;

        var pressed = eventData.pointerPressRaycast.gameObject;
        if (pressed == null) return false;

        var target = ExecuteEvents.GetEventHandler<IPointerClickHandler>(pressed);
        if (target == null) return false;

        var released       = RaycastTop(eventData);
        var releasedTarget = released != null ? ExecuteEvents.GetEventHandler<IPointerClickHandler>(released) : null;
        if (releasedTarget != null && releasedTarget != target) return false;

        ExecuteEvents.Execute(target, eventData, ExecuteEvents.pointerClickHandler);
        return true;
    }

    private static readonly List<RaycastResult> Results = new();

    private static GameObject RaycastTop(PointerEventData eventData)
    {
        if (EventSystem.current == null) return null;

        Results.Clear();
        EventSystem.current.RaycastAll(eventData, Results);
        return Results.Count > 0 ? Results[0].gameObject : null;
    }
}
