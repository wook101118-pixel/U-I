using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Renderer))]
    public class LaserSound : MonoBehaviour
    {
        private Renderer laser;
        private bool     playing;

        private void Awake()
        {
            laser = GetComponent<Renderer>();
        }

        private void Update()
        {
            SetPlaying(laser.enabled && IsOnScreen());
        }

        private void OnDisable()
        {
            SetPlaying(false);
        }

        private bool IsOnScreen()
        {
            Camera cam = Camera.main;
            if (cam == null) return false;

            Bounds  bounds = laser.bounds;
            Vector3 center = cam.transform.position;
            float   height = cam.orthographicSize;
            float   width  = height * cam.aspect;

            return bounds.min.x < center.x + width  && bounds.max.x > center.x - width &&
                   bounds.min.y < center.y + height && bounds.max.y > center.y - height;
        }

        private void SetPlaying(bool play)
        {
            if (play == playing) return;

            playing = play;

            if (play) SoundManager.Instance.PlayLoop((int)SfxId.Laser);
            else      SoundManager.Instance.StopLoop((int)SfxId.Laser);
        }
    }
}
