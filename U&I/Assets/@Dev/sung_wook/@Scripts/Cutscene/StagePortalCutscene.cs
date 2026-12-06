using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace sung_wook
{
    public class StagePortalCutscene : MonoBehaviour
    {
        [SerializeField] private PlayableDirector director;

        private Player                            player;
        private FileExplorerToggle                explorer;
        private bool                              playing;

        private void Start()
        {
            if (director == null) return;

            if (SceneManager.GetActiveScene().name != Define.SceneNames.GameStage_00.ToString())
            {
                director.time = 0;
                director.Play();
                CutsceneSkip.SkipToEnd(director);
                return;
            }

            player   = FindFirstObjectByType<Player>();
            explorer = FindFirstObjectByType<FileExplorerToggle>();

            director.stopped += HandleStopped;
            SetLocked(true);

            director.time = 0;
            director.Play();
        }

        private void Update()
        {
            if (playing && CutsceneSkip.TrySkip(this)) CutsceneSkip.SkipToEnd(director);
        }

        private void OnDisable()
        {
            if (director != null) director.stopped -= HandleStopped;
            if (playing) SetLocked(false);
        }

        private void HandleStopped(PlayableDirector stoppedDirector)
        {
            SetLocked(false);
        }

        private void SetLocked(bool locked)
        {
            playing = locked;

            if (locked) CutsceneSkip.Begin(this, director.playableAsset != null ? director.playableAsset.name : name);
            else        CutsceneSkip.End(this);

            HideDuringCutscene.SetCutscene(locked);
            if (explorer != null) explorer.Block(locked);

            if (player == null) return;

            if (locked) player.SetControlEnabled(false, true);
            if (player.InputReader != null) player.InputReader.SetMoveLocked(locked);
            if (!locked) player.SetControlEnabled(true);
        }
    }
}
