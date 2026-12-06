using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace sung_wook
{
    public class CameraBorderConfiner : CinemachineExtension
    {
        [SerializeField] private List<Collider2D> borders    = new List<Collider2D>();
        [SerializeField] private float            exitMargin = 1f;
        [SerializeField] private float            blendTime  = 0.5f;

        public Collider2D Current { get; private set; }

        private CinemachineConfiner2D confiner;
        private bool                  switchPending;
        private bool                  snapPending;
        private Vector3               blendStart;
        private float                 blendElapsed;
        private Vector3               lastPosition;
        private bool                  hasLastPosition;
        private bool                  holdingSmoothing;
        private float                 savedDamping;
        private float                 savedSlowingDistance;

        protected override void Awake()
        {
            base.Awake();

            foreach (CinemachineConfiner2D candidate in GetComponents<CinemachineConfiner2D>())
            {
                if (confiner == null || (confiner.BoundingShape2D == null && candidate.BoundingShape2D != null))
                    confiner = candidate;
            }

            foreach (Collider2D border in borders)
            {
                if (border == null) continue;

                border.isTrigger     = true;
                border.excludeLayers = ~0;
            }
        }

        private void Update()
        {
            CinemachineVirtualCameraBase vcam = ComponentOwner;
            if (confiner == null || vcam == null || vcam.Follow == null) return;

            Collider2D next = Select(vcam.Follow.position);
            if (next != null && next != Current)
                SwitchTo(vcam, next);

            if (!snapPending || !hasLastPosition) return;

            snapPending = false;
            confiner.BakeBoundingShape(vcam, 1f);
            vcam.PreviousStateIsValid = false;
        }

        private void SwitchTo(CinemachineVirtualCameraBase vcam, Collider2D next)
        {
            bool blend = Current != null && hasLastPosition;

            Current                  = next;
            confiner.BoundingShape2D = next;
            confiner.InvalidateBoundingShapeCache();

            if (!blend)
            {
                snapPending = true;
                return;
            }

            confiner.BakeBoundingShape(vcam, 1f);
            HoldConfinerSmoothing(true);
            switchPending = true;
        }

        protected override void OnDestroy()
        {
            HoldConfinerSmoothing(false);
            base.OnDestroy();
        }

        private void HoldConfinerSmoothing(bool hold)
        {
            if (confiner == null || hold == holdingSmoothing) return;

            holdingSmoothing = hold;

            if (hold)
            {
                savedDamping             = confiner.Damping;
                savedSlowingDistance     = confiner.SlowingDistance;
                confiner.Damping         = 0f;
                confiner.SlowingDistance = 0f;
            }
            else
            {
                confiner.Damping         = savedDamping;
                confiner.SlowingDistance = savedSlowingDistance;
            }
        }

        private Collider2D Select(Vector2 point)
        {
            if (IsUsable(Current) && Vector2.Distance(Current.ClosestPoint(point), point) <= exitMargin)
                return Current;

            Collider2D best     = null;
            float      bestArea = float.MaxValue;

            foreach (Collider2D border in borders)
            {
                if (!IsUsable(border) || !border.OverlapPoint(point)) continue;

                Vector3 size = border.bounds.size;
                float   area = size.x * size.y;
                if (area >= bestArea) continue;

                best     = border;
                bestArea = area;
            }

            return best;
        }

        private static bool IsUsable(Collider2D border)
        {
            return border != null && border.isActiveAndEnabled;
        }

        protected override void PostPipelineStageCallback(
            CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize) return;

            bool continuous = hasLastPosition && vcam.PreviousStateIsValid && deltaTime >= 0f;

            if (switchPending)
            {
                switchPending = false;

                if (continuous)
                {
                    blendStart   = lastPosition - state.GetCorrectedPosition();
                    blendStart.z = 0f;
                    blendElapsed = 0f;
                }
            }

            if (!continuous)
                blendStart = Vector3.zero;

            if (blendStart != Vector3.zero)
            {
                blendElapsed += deltaTime;

                float t = blendTime > 0f ? Mathf.Clamp01(blendElapsed / blendTime) : 1f;
                state.PositionCorrection += blendStart * (1f - Mathf.SmoothStep(0f, 1f, t));

                if (t >= 1f) blendStart = Vector3.zero;
            }

            if (blendStart == Vector3.zero)
                HoldConfinerSmoothing(false);

            lastPosition    = state.GetCorrectedPosition();
            hasLastPosition = true;
        }
    }
}
