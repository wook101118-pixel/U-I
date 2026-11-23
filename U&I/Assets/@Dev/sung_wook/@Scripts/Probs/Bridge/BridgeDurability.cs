using System.Collections.Generic;
using UnityEngine;

namespace sung_wook
{
    public class BridgeDurability : MonoBehaviour
    {
        [SerializeField] private BuildingConstruction construction;
        [SerializeField] private int                  maxCrossings = 3;
        [SerializeField] private LayerMask            countLayers  = 1; 
        [SerializeField] private float                zoneHeight   = 2f;

        [Header("HUD")]
        [SerializeField] private SpriteRenderer[] hudPips;
        [SerializeField] private Color            pipFullColor ;
        [SerializeField] private Color            pipEmptyColor;

        private enum Side { Left, Right }

        private class Visitor
        {
            public Side  EntrySide;
            public float LastX;
        }

        private readonly Dictionary<Object, Visitor> _inside  = new();
        private readonly HashSet<Object>             _seen    = new();
        private readonly List<Object>                _leaving = new();
        private readonly Collider2D[]                _hits    = new Collider2D[32];

        private int _remaining;

        public int Remaining    => _remaining;
        public int MaxCrossings => maxCrossings;

        private void Awake()
        {
            if (construction == null) construction = GetComponent<BuildingConstruction>();
            if (construction != null) construction.Built += ResetDurability;

            ResetDurability();
        }

        private void OnDestroy()
        {
            if (construction != null) construction.Built -= ResetDurability;
        }

        private void OnDisable()
        {
            _inside.Clear();
        }

        public void ResetDurability()
        {
            _remaining = Mathf.Max(0, maxCrossings);
            _inside.Clear();
            UpdateHud();
        }

        private void FixedUpdate()
        {
            if (construction == null || !construction.IsBuilt || construction.IsAnimating || _remaining <= 0)
            {
                _inside.Clear();
                return;
            }

            if (!construction.TryGetBounds(out var bounds)) return;

            float centerX = bounds.center.x;
            var   zoneCenter = new Vector2(bounds.center.x, (bounds.min.y + bounds.max.y + zoneHeight) * 0.5f);
            var   zoneSize   = new Vector2(bounds.size.x, bounds.size.y + zoneHeight);

            var filter = new ContactFilter2D { useLayerMask = true, layerMask = countLayers, useTriggers = false };
            int count  = Physics2D.OverlapBox(zoneCenter, zoneSize, 0f, filter, _hits);

            _seen.Clear();
            for (int i = 0; i < count; i++)
            {
                var body = _hits[i] != null ? _hits[i].attachedRigidbody : null;
                if (body == null || body.bodyType == RigidbodyType2D.Static) continue;
                if (body.transform.IsChildOf(transform)) continue;
                if (!_seen.Add(body)) continue;

                float x = body.position.x;
                if (_inside.TryGetValue(body, out var visitor))
                {
                    visitor.LastX = x;
                }
                else
                {
                    _inside[body] = new Visitor { EntrySide = x < centerX ? Side.Left : Side.Right, LastX = x };
                }
            }

            _leaving.Clear();
            foreach (var pair in _inside)
            {
                if (!_seen.Contains(pair.Key)) _leaving.Add(pair.Key);
            }

            foreach (var key in _leaving)
            {
                var visitor = _inside[key];
                _inside.Remove(key);

                if (key == null) continue;

                var exitSide = visitor.LastX < centerX ? Side.Left : Side.Right;
                if (exitSide != visitor.EntrySide) Cross();
            }
        }

        private void Cross()
        {
            if (_remaining <= 0) return;

            _remaining--;
            UpdateHud();

            if (_remaining <= 0)
            {
                _inside.Clear();
                construction.Demolish();
            }
        }

        private void UpdateHud()
        {
            if (hudPips == null) return;

            for (int i = 0; i < hudPips.Length; i++)
            {
                var pip = hudPips[i];
                if (pip == null) continue;

                bool used = i < maxCrossings;
                pip.gameObject.SetActive(used);
                if (used) pip.color = i < _remaining ? pipFullColor : pipEmptyColor;
            }
        }
    }
}
