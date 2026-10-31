using UnityEngine;

namespace sung_wook.Utils
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField]
        private Transform  target;
        [SerializeField]
        private Vector3    offset      = new Vector3(0f, 0f ,-10f);
        [SerializeField]
        private float      smoothTime  = 0.25f;
        private Vector3    _velocity   = Vector3.zero;

        private void Update()
        {
            Vector3 targetPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, smoothTime);
        }
    }
}