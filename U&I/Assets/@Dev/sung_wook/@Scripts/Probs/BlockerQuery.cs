using UnityEngine;

namespace sung_wook
{
    public static class BlockerQuery
    {
        private static readonly Collider2D[] Buffer = new Collider2D[32];

        public static bool AnyActorIn(Vector2 center, Vector2 size, LayerMask layers, Transform ignoreRoot = null)
        {
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = layers, useTriggers = false };
            int count  = Physics2D.OverlapBox(center, size, 0f, filter, Buffer);

            for (int i = 0; i < count; i++)
            {
                var hit = Buffer[i];
                if (hit == null) continue;
                if (ignoreRoot != null && hit.transform.IsChildOf(ignoreRoot)) continue;
                if (IsActor(hit)) return true;
            }

            return false;
        }

        public static bool IsActor(Collider2D hit)
        {
            var owner = hit.attachedRigidbody != null ? hit.attachedRigidbody.gameObject : hit.gameObject;

            return owner.GetComponentInParent<AbstractAgent>() != null || owner.GetComponent<WeightSource>() != null;
        }
    }
}
