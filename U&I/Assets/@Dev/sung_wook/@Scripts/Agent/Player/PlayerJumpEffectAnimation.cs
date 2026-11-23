using sung_wook.Utils;
using UnityEngine;

namespace sung_wook
{
    public class PlayerJumpEffectAnimation : MonoBehaviour
    {
        [SerializeField]
        private Animator jumpAnimator;
        [SerializeField] 
        private Animator landingAnimator;
        [SerializeField] 
        private Vector3 positionOffset;
        [SerializeField] 
        private AnimatorHashDataSO JUMP;
        [SerializeField] 
        private AnimatorHashDataSO LANDING;

        public Vector3 TakeoffPosition { get; private set; }
        public Vector3 LandingPosition { get; private set; }

        private bool ownsAnimators;

        public void CopyAnimators(PlayerJumpEffectAnimation source)
        {
            jumpAnimator    = Instantiate(source.jumpAnimator);
            landingAnimator = Instantiate(source.landingAnimator);
            ownsAnimators   = true;
        }

        private void OnDestroy()
        {
            if (!ownsAnimators) return;

            if (jumpAnimator)    Destroy(jumpAnimator.gameObject);
            if (landingAnimator) Destroy(landingAnimator.gameObject);
        }

        public void JumpHandler(Vector3 position)
        {
            TakeoffPosition = position;
            jumpAnimator.transform.position = TakeoffPosition + positionOffset;
            jumpAnimator.ResetTrigger(JUMP.HashValue);
            jumpAnimator.SetTrigger(JUMP.HashValue);
        }

        public void LandingHandler(Vector3 position)
        {
            LandingPosition = position;
            landingAnimator.transform.position = LandingPosition + positionOffset;
            landingAnimator.ResetTrigger(LANDING.HashValue);
            landingAnimator.SetTrigger(LANDING.HashValue);
        }
    }
}