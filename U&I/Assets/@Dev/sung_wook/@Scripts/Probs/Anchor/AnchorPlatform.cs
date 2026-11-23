using System.Collections.Generic;
using UnityEngine;

namespace sung_wook
{
    public class AnchorPlatform : MonoBehaviour
    {
        [SerializeField] private string               anchorGroup = "Anchor";
        [SerializeField] private BuildingConstruction construction;

        private class MarkState
        {
            public Linker         Linker;
            public Vector3        LocalOffset;
            public AnchorPlatform Holder;
        }

        private static readonly Dictionary<string, MarkState> Marks   = new();
        private static readonly List<AnchorPlatform>          Anchors = new();

        public string AnchorGroup => anchorGroup;

        private void Awake()
        {
            Anchors.Add(this);

            if (construction == null) construction = GetComponent<BuildingConstruction>();
            if (construction == null) return;

            construction.BuildStarted    += TakeMarkIfWaiting;
            construction.Built           += TakeMarkIfWaiting;
            construction.DemolishStarted += ReleaseHeldMark;
            construction.Demolished      += ReleaseHeldMark;
        }

        private void OnDestroy()
        {
            Anchors.Remove(this);

            if (construction != null)
            {
                construction.BuildStarted    -= TakeMarkIfWaiting;
                construction.Built           -= TakeMarkIfWaiting;
                construction.DemolishStarted -= ReleaseHeldMark;
                construction.Demolished      -= ReleaseHeldMark;
            }

            ReleaseHeldMark();
        }

        public void AttachMark(Linker linker, Vector3 markWorldPosition)
        {
            Marks[anchorGroup] = new MarkState
            {
                Linker      = linker,
                LocalOffset = transform.InverseTransformPoint(markWorldPosition),
                Holder      = this,
            };
        }

        public static void DetachMark(Linker linker)
        {
            string found = null;
            foreach (var pair in Marks)
            {
                if (pair.Value.Linker == linker)
                {
                    found = pair.Key;
                    break;
                }
            }

            if (found != null) Marks.Remove(found);
        }

        private void ReleaseHeldMark()
        {
            if (!Marks.TryGetValue(anchorGroup, out var mark) || mark.Holder != this) return;

            mark.Holder = null;

            foreach (var other in Anchors)
            {
                if (other == this || other.anchorGroup != anchorGroup || other.construction == null) continue;
                if (!other.construction.IsBuilt) continue;

                other.TakeMarkIfWaiting();
                return;
            }

            if (mark.Linker != null) mark.Linker.SetMarkSuspended(true);
        }

        private void TakeMarkIfWaiting()
        {
            if (!Marks.TryGetValue(anchorGroup, out var mark) || mark.Holder != null || mark.Linker == null) return;

            mark.Holder = this;
            mark.Linker.SetMarkPosition(transform.TransformPoint(mark.LocalOffset));
            mark.Linker.SetMarkSuspended(false);
        }
    }
}
