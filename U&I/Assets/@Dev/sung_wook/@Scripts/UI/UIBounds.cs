using UnityEngine;

public static class UIBounds
{
    private static readonly Vector3[] Corners = new Vector3[4];

    public static Vector3 GetWorldFix(RectTransform rect, RectTransform area)
    {
        if (rect == null || area == null) return Vector3.zero;

        rect.GetWorldCorners(Corners);
        Vector2 min = area.InverseTransformPoint(Corners[0]);
        Vector2 max = area.InverseTransformPoint(Corners[2]);
        Rect bounds = area.rect;

        Vector2 fix = Vector2.zero;

        if (max.x - min.x > bounds.width) fix.x = bounds.xMin - min.x;
        else if (min.x < bounds.xMin)     fix.x = bounds.xMin - min.x;
        else if (max.x > bounds.xMax)     fix.x = bounds.xMax - max.x;

        if (max.y - min.y > bounds.height) fix.y = bounds.yMax - max.y;
        else if (min.y < bounds.yMin)      fix.y = bounds.yMin - min.y;
        else if (max.y > bounds.yMax)      fix.y = bounds.yMax - max.y;

        return area.TransformVector(fix);
    }
    public static Vector3 GetWorldCenter(RectTransform rect)
    {
        rect.GetWorldCorners(Corners);
        return (Corners[0] + Corners[2]) * 0.5f;
    }

    public static Vector3 GetWorldSize(RectTransform rect)
    {
        rect.GetWorldCorners(Corners);
        return Corners[2] - Corners[0];
    }
}
