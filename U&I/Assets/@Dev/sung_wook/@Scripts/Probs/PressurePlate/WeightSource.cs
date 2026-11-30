using System;
using UnityEngine;

namespace sung_wook
{
    public class WeightSource : MonoBehaviour, IWeightProvider
    {
        [SerializeField] private int weight = 1;

        private Collider2D body;

        public int Weight
        {
            get => weight;
            set => weight = Mathf.Max(0, value);
        }

        private void Awake()
        {
            body = Array.Find(GetComponentsInChildren<Collider2D>(), c => !c.isTrigger);
        }

        private void OnEnable()
        {
            WeightProviders.Register(this);
        }

        private void OnDisable()
        {
            WeightProviders.Unregister(this);
        }

        public int GetWeightIn(Bounds area)
        {
            if (body == null || !body.enabled) return 0;

            Bounds b = body.bounds;
            bool inside = b.min.x <= area.max.x && b.max.x >= area.min.x &&
                          b.min.y <= area.max.y && b.max.y >= area.min.y;

            return inside ? weight : 0;
        }
    }
}
