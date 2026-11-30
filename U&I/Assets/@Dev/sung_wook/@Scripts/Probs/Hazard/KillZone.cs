using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Collider2D))]
    public class KillZone : MonoBehaviour
    {
        [SerializeField] private bool passWhileDashing;

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryKill(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryKill(other);
        }

        private void TryKill(Collider2D other)
        {
            if (other.isTrigger) return;

            var player = other.GetComponentInParent<Player>();
            if (player == null || player.IsDead) return;
            if (passWhileDashing && player.Dash.isDashing) return;

            player.Die();
        }
    }
}
