using System.Collections;
using sung_wook.Utils;
using UnityEngine;
using Unity.Cinemachine;

namespace sung_wook
{
    public class CameraManager : MonoSingleton<CameraManager>
    {
        [SerializeField] private CinemachineCamera[] allVirtualCameras;
        [SerializeField] private float               fallPanAmount = 0.25f;
        [SerializeField] private float               fallYPanTime = 0.35f;

        public float                                 fallSpeedYDampingChangeThreshold = -15f;

        public bool                                  IsLerpingYDamping { get; private set; }
        public bool                                  LerpedFormPlayerFalling { get; set; }

        private CinemachinePositionComposer          positionComposer;
        private float                                normYPanAmount;

        protected override bool Persistent => false;

        protected override void Awake()
        {
            base.Awake();
            
            foreach (CinemachineCamera camera in allVirtualCameras)
            {
                if (!camera.enabled || !camera.gameObject.activeInHierarchy)
                {
                    continue;
                }

                positionComposer = camera.GetComponent<CinemachinePositionComposer>();

                normYPanAmount = positionComposer.Damping.y;
                break;
            }
        }

        public void LerpYDamping(bool isPlayerFalling)
        {
            if (IsLerpingYDamping || positionComposer == null) return;

            StartCoroutine(LerpYAction(isPlayerFalling));
        }

        private IEnumerator LerpYAction(bool isPlayerFalling)
        {
            IsLerpingYDamping = true;
            LerpedFormPlayerFalling = isPlayerFalling;

            float startDamping = positionComposer.Damping.y;
            float targetDamping = isPlayerFalling ? fallPanAmount : normYPanAmount;

            float elapsedTime = 0f;

            while (elapsedTime < fallYPanTime)
            {
                elapsedTime += Time.deltaTime;
                
                positionComposer.Damping.y = Mathf.Lerp(startDamping, targetDamping,elapsedTime / fallYPanTime);

                yield return null;
            }

            positionComposer.Damping.y = targetDamping;
            IsLerpingYDamping = false;
        }
    }
}
