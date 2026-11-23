using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace sung_wook
{
    [RequireComponent(typeof(Tilemap))]
    public class NoLinkZone : MonoBehaviour
    {
        [SerializeField] private Color zoneColor;
        [SerializeField] private Color refusedColor;
        [SerializeField] private float flashTime    = 0.25f;

        private static readonly List<NoLinkZone> Zones = new();

        private Tilemap   _tilemap;
        private Coroutine _flash;

        private void Awake()
        {
            _tilemap       = GetComponent<Tilemap>();
            _tilemap.color = zoneColor;
        }

        private void OnEnable()  => Zones.Add(this);
        private void OnDisable() => Zones.Remove(this);

        public static bool Contains(Vector3 worldPosition, out NoLinkZone zone)
        {
            foreach (var z in Zones)
            {
                if (z._tilemap != null && z._tilemap.HasTile(z._tilemap.WorldToCell(worldPosition)))
                {
                    zone = z;
                    return true;
                }
            }

            zone = null;
            return false;
        }

        public void FlashRefused()
        {
            if (!isActiveAndEnabled) return;
            if (_flash != null) StopCoroutine(_flash);
            _flash = StartCoroutine(Flash());
        }

        private IEnumerator Flash()
        {
            _tilemap.color = refusedColor;
            yield return new WaitForSecondsRealtime(flashTime);
            _tilemap.color = zoneColor;
            _flash = null;
        }
    }
}
