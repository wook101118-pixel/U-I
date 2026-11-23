using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(PlatformEffector2D))]
    public class OneWayPlatform : MonoBehaviour
    {
        public enum PassDirection
        {
            FromBelow,
            FromAbove,
        }

        [SerializeField] private PassDirection  passFrom = PassDirection.FromBelow;
        [SerializeField] private SpriteRenderer arrowVisual;

        public PassDirection PassFrom => passFrom;

        private void Awake()
        {
            Apply();
        }

        private void OnValidate()
        {
            if (arrowVisual != null) arrowVisual.flipY = passFrom == PassDirection.FromAbove;
        }

        private void Apply()
        {
            var effector = GetComponent<PlatformEffector2D>();
            effector.useOneWay        = true;
            effector.rotationalOffset = passFrom == PassDirection.FromBelow ? 0f : 180f;

            foreach (var c in GetComponents<Collider2D>())
            {
                c.usedByEffector = true;
            }

            if (arrowVisual != null) arrowVisual.flipY = passFrom == PassDirection.FromAbove;
        }
    }
}
