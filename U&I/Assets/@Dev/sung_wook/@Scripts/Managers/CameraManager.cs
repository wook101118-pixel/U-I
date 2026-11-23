using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

namespace sung_wook
{
    public class CameraManager : MonoBehaviour
    {
        private static CameraManager instance;

        public static CameraManager Instance
        {
            get
            {
                if (instance == null)
                    instance = FindFirstObjectByType<CameraManager>();
                return instance;
            }
        }

        [SerializeField] private CinemachineCamera[] allVirtualCameras;
        [SerializeField] private float fallPanAmount = 0.25f;
        [SerializeField] private float fallYPanTime = 0.35f;

        public float fallSpeedYDampingChangeThreshold = -15f;

        public bool IsLerpingYDamping { get; private set; }
        public bool LerpedFormPlayerFalling { get; set; }

        private CinemachinePositionComposer positionComposer;
        private float normYPanAmount;

        private void Awake()
        {
            if (instance != null && instance != this && instance.gameObject.scene == gameObject.scene)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;

            foreach (CinemachineCamera camera in allVirtualCameras)
            {
                if (!camera.enabled || !camera.gameObject.activeInHierarchy)
                {
                    continue;
                }

                positionComposer =
                    camera.GetComponent<CinemachinePositionComposer>();

                normYPanAmount = positionComposer.Damping.y;
                break;
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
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

                positionComposer.Damping.y = Mathf.Lerp(startDamping, targetDamping,
                    elapsedTime / fallYPanTime);

                yield return null;
            }

            positionComposer.Damping.y = targetDamping;
            IsLerpingYDamping = false;
        }
    }
}
