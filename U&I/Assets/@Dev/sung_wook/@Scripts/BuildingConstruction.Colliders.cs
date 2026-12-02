using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public partial class BuildingConstruction
{
    #region Progressive Colliders

    private class TileColliderState
    {
        public Tilemap                                            Tilemap;
        public readonly Dictionary<Vector3Int, Tile.ColliderType> Original = new();
        public readonly HashSet<Vector3Int>                       Solid    = new();
        public bool                                               PerTileUnsupported;
    }

    private class BoxColliderState
    {
        public Vector2 Size;
        public Vector2 Offset;
        public float   Fraction = -1f;
    }

    private readonly Dictionary<TilemapCollider2D, TileColliderState> _tileStates = new();
    private readonly Dictionary<BoxCollider2D, BoxColliderState>      _boxStates  = new();
    private bool      _progressiveActive;
    private Coroutine _colliderRoutine;

    private void BeginProgressiveColliders()
    {
        if (!progressiveColliders || targetColliders == null) return;

        if (!_progressiveActive)
        {
            _progressiveActive = true;
            CaptureColliderStates();
        }

        ApplyProgressiveColliders();

        if (_colliderRoutine == null && isActiveAndEnabled)
        {
            _colliderRoutine = StartCoroutine(ProgressiveColliderRoutine());
        }
    }

    private IEnumerator ProgressiveColliderRoutine()
    {
        while (_progressiveActive && _routine != null)
        {
            if (useUnscaledTime) yield return new WaitForSecondsRealtime(colliderUpdateInterval);
            else                 yield return new WaitForSeconds(colliderUpdateInterval);

            if (_progressiveActive) ApplyProgressiveColliders();
        }

        _colliderRoutine = null;
    }

    private void EndProgressiveColliders()
    {
        if (_colliderRoutine != null)
        {
            StopCoroutine(_colliderRoutine);
            _colliderRoutine = null;
        }

        if (!_progressiveActive) return;
        _progressiveActive = false;

        foreach (var pair in _tileStates)
        {
            var state = pair.Value;
            if (state.Tilemap == null) continue;

            foreach (var cell in state.Original)
            {
                if (state.Tilemap.GetColliderType(cell.Key) != cell.Value)
                {
                    state.Tilemap.SetColliderType(cell.Key, cell.Value);
                }
            }
        }

        foreach (var pair in _boxStates)
        {
            if (pair.Key == null) continue;

            pair.Key.size   = pair.Value.Size;
            pair.Key.offset = pair.Value.Offset;
        }

        _tileStates.Clear();
        _boxStates.Clear();
    }

    private void CaptureColliderStates()
    {
        _tileStates.Clear();
        _boxStates.Clear();

        foreach (var c in targetColliders)
        {
            if (c is TilemapCollider2D tileCollider && tileCollider.TryGetComponent(out Tilemap tilemap))
            {
                var state = new TileColliderState { Tilemap = tilemap };
                foreach (var cell in tilemap.cellBounds.allPositionsWithin)
                {
                    if (tilemap.HasTile(cell)) state.Original[cell] = tilemap.GetColliderType(cell);
                }
                _tileStates[tileCollider] = state;
            }
            else if (c is BoxCollider2D box)
            {
                _boxStates[box] = new BoxColliderState { Size = box.size, Offset = box.offset };
            }
        }
    }

    private void ApplyProgressiveColliders()
    {
        float width   = _effectBounds.size.x;
        float revealX = _effectBounds.min.x + Mathf.Clamp01(progressCurve.Evaluate(_progress)) * width;
        bool  anyTile = false;

        foreach (var pair in _tileStates)
        {
            var collider = pair.Key;
            var state    = pair.Value;
            if (collider == null || state.Tilemap == null) continue;

            if (state.PerTileUnsupported)
            {
                bool allRevealed = revealX >= _effectBounds.max.x - 0.001f;
                anyTile |= allRevealed;
                collider.enabled = allRevealed;
                continue;
            }

            foreach (var cell in state.Original)
            {
                var rect = GetCellWorldRect(state.Tilemap, cell.Key);

                bool wasSolid = state.Solid.Contains(cell.Key);
                bool solid    = rect.xMax <= revealX + 0.001f;

                if (solid && !wasSolid && IsAreaBlocked(rect)) solid = false;
                if (solid == wasSolid) continue;

                var wanted = solid ? cell.Value : Tile.ColliderType.None;
                state.Tilemap.SetColliderType(cell.Key, wanted);

                if (state.Tilemap.GetColliderType(cell.Key) != wanted && wanted != cell.Value)
                {
                    state.PerTileUnsupported = true;
                    break;
                }

                if (solid) state.Solid.Add(cell.Key);
                else       state.Solid.Remove(cell.Key);
            }

            if (state.PerTileUnsupported)
            {
                collider.enabled = false;
                continue;
            }

            bool hasSolid = state.Solid.Count > 0;
            anyTile |= hasSolid;
            collider.enabled = hasSolid;
        }

        foreach (var pair in _boxStates)
        {
            var box   = pair.Key;
            var state = pair.Value;
            if (box == null) continue;

            float fraction = GetRevealedFraction(box, state, revealX, out var solidRect);

            if (fraction > state.Fraction && fraction > 0f && IsAreaBlocked(solidRect))
            {
                fraction = Mathf.Max(0f, state.Fraction);
            }

            state.Fraction = fraction;
            ApplyBoxFraction(box, state, fraction);
            box.enabled = fraction > 0.001f;
        }

        foreach (var c in targetColliders)
        {
            if (c is CompositeCollider2D composite) composite.enabled = anyTile;
        }
    }

    private static Rect GetCellWorldRect(Tilemap tilemap, Vector3Int cell)
    {
        Vector3 a = tilemap.CellToWorld(cell);
        Vector3 b = tilemap.CellToWorld(cell + new Vector3Int(1, 1, 0));
        return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
    }

    private static float GetRevealedFraction(BoxCollider2D box, BoxColliderState state, float revealX, out Rect solidRect)
    {
        var t      = box.transform;
        var half   = state.Size * 0.5f;
        Vector3 p0 = t.TransformPoint(state.Offset - half);
        Vector3 p1 = t.TransformPoint(state.Offset + half);

        float minX = Mathf.Min(p0.x, p1.x), maxX = Mathf.Max(p0.x, p1.x);
        float minY = Mathf.Min(p0.y, p1.y), maxY = Mathf.Max(p0.y, p1.y);

        float fraction = maxX > minX ? Mathf.Clamp01((revealX - minX) / (maxX - minX)) : (revealX >= maxX ? 1f : 0f);
        solidRect = Rect.MinMaxRect(minX, minY, Mathf.Lerp(minX, maxX, fraction), maxY);
        return fraction;
    }

    private static void ApplyBoxFraction(BoxCollider2D box, BoxColliderState state, float fraction)
    {
        float sizeX = state.Size.x * fraction;
        bool  flipped = box.transform.lossyScale.x < 0f;
        float left    = state.Offset.x - state.Size.x * 0.5f;
        float right   = state.Offset.x + state.Size.x * 0.5f;
        float centerX = flipped ? right - sizeX * 0.5f : left + sizeX * 0.5f;

        box.size   = new Vector2(Mathf.Max(sizeX, 0.0001f), state.Size.y);
        box.offset = new Vector2(centerX, state.Offset.y);
    }

    private bool IsAreaBlocked(Rect rect)
    {
        if (colliderBlockers.value == 0) return false;

        const float inset = 0.05f;
        var size = new Vector2(Mathf.Max(0.01f, rect.width - inset * 2f), Mathf.Max(0.01f, rect.height - inset * 2f));
        return sung_wook.BlockerQuery.AnyActorIn(rect.center, size, colliderBlockers, transform);
    }

    #endregion
}