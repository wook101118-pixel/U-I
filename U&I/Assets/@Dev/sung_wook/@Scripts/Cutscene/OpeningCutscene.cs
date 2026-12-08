using UnityEngine;
using UnityEngine.Playables;

namespace sung_wook
{
    public class OpeningCutscene : MonoBehaviour
    {
        [SerializeField] private PlayableDirector director;
        [SerializeField] private Player           player;
        [SerializeField] private Vector2          dropVelocity = new Vector2(0f, 5f);
        [SerializeField] private PortalSuction    portal;
        [SerializeField] private string           nextScenePath;
        [SerializeField] private float            fadeTime = 0.5f;

        private FileExplorerToggle                explorer;
        private Animator                          animator;
        private Transform                         rendererTransform;
        private Vector3                           rendererPosition;
        private bool                              playing;
        private bool                              skipped;

        private void Start()
        {
            if (director == null || player == null) return;

            explorer = FindFirstObjectByType<FileExplorerToggle>();
            director.stopped += HandleStopped;
            if (portal != null) portal.OnAbsorbed.AddListener(LoadNext);

            animator = player.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                rendererTransform = animator.transform;
                rendererPosition  = rendererTransform.localPosition;
            }

            SetLocked(true);
            player.Movement.Rigid2D.simulated = false;

            director.time = 0;
            director.Play();
        }

        private void Update()
        {
            if (!playing || skipped || !CutsceneSkip.TrySkip(this)) return;

            if (string.IsNullOrEmpty(nextScenePath))
            {
                CutsceneSkip.SkipToEnd(director);
                return;
            }

            skipped = true;
            director.Pause();
            CutsceneSkip.End(this);
            LoadNext();
        }

        private void OnDisable()
        {
            if (director != null) director.stopped -= HandleStopped;
            if (portal != null) portal.OnAbsorbed.RemoveListener(LoadNext);
            if (playing) SetLocked(false);
        }

        public void Drop()
        {
            if (player == null) return;

            var rigid = player.Movement.Rigid2D;
            if (rigid.simulated) return;

            rigid.simulated      = true;
            rigid.linearVelocity = dropVelocity;
        }

        private void LoadNext()
        {
            if (string.IsNullOrEmpty(nextScenePath)) return;

            SceneFade.Load(nextScenePath, fadeTime);
        }

        private void HandleStopped(PlayableDirector stoppedDirector)
        {
            if (portal != null && animator != null) animator.enabled = false;
            else if (rendererTransform != null) rendererTransform.localPosition = rendererPosition;
            Drop();
            SetLocked(false);
        }

        private void SetLocked(bool locked)
        {
            playing = locked;

            if (locked) CutsceneSkip.Begin(this, director.playableAsset != null ? director.playableAsset.name : name);
            else        CutsceneSkip.End(this);

            HideDuringCutscene.SetCutscene(locked);
            if (explorer != null) explorer.Block(locked);

            if (locked) player.SetControlEnabled(false, true);
            if (player.InputReader != null) player.InputReader.SetMoveLocked(locked);
            if (!locked) player.SetControlEnabled(true);
        }
    }
}
