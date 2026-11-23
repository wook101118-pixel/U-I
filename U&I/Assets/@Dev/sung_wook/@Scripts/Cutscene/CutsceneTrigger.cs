using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

namespace sung_wook
{
    [RequireComponent(typeof(Collider2D))]
    public class CutsceneTrigger : MonoBehaviour
    {
        [SerializeField] private PlayableDirector director;
        [SerializeField] private DialogSystem     dialog;
        [SerializeField] private GameObject       dialogCamera;
        [SerializeField] private bool             playOnce = true;

        private bool                              played;
        private bool                              busy;
        private Player                            playerInRange;

        private FileExplorerToggle                explorer;
        private bool                              explorerBlocked;
        private bool                              inCutscene;
        private Player                            cutscenePlayer;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<Player>();
            if (player == null) return;

            SetPlayerInRange(player);

            if (busy || (played && playOnce)) return;

            played = true;
            StartCoroutine(Play(player, true));
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var player = other.GetComponentInParent<Player>();
            if (player != null && player == playerInRange) SetPlayerInRange(null);
        }

        private void OnDisable()
        {
            SetPlayerInRange(null);
            StopPlaying();
        }

        private void SetPlayerInRange(Player player)
        {
            if (playerInRange == player) return;

            if (playerInRange != null && playerInRange.InputReader != null)
                playerInRange.InputReader.OnInteractionKeyPressed -= HandleInteractionKey;

            playerInRange = player;

            if (playerInRange != null && playerInRange.InputReader != null)
                playerInRange.InputReader.OnInteractionKeyPressed += HandleInteractionKey;
        }

        private void HandleInteractionKey(bool pressed)
        {
            var player = playerInRange;
            if (!pressed || busy || !played || dialog == null || player == null || !player.CanControl) return;

            if (player.Interaction != null && player.Interaction.HasInteractableTarget) return;

            StartCoroutine(Play(player, false));
        }

        private IEnumerator Play(Player player, bool withTimeline)
        {
            busy = true;
            
            BlockExplorer(true);

            if (dialogCamera != null && dialog != null) dialogCamera.SetActive(true);

            if (withTimeline && director != null && director.playableAsset != null)
            {
                SetCutscene(player, true);
                director.time = 0;
                director.Play();
                yield return null;
                yield return new WaitWhile(() => director != null && director.state == PlayState.Playing);
                SetCutscene(player, false);
            }

            if (dialog != null)
            {
                yield return null;
                yield return new WaitUntil(dialog.UpdateDialog);
            }

            if (dialogCamera != null) dialogCamera.SetActive(false);
            BlockExplorer(false);
            busy = false;
        }

        private void StopPlaying()
        {
            if (!busy) return;

            StopAllCoroutines();
            if (inCutscene) SetCutscene(cutscenePlayer, false);
            if (dialogCamera != null) dialogCamera.SetActive(false);
            BlockExplorer(false);
            busy = false;
        }

        private void BlockExplorer(bool block)
        {
            if (block == explorerBlocked) return;

            if (explorer == null) explorer = FindFirstObjectByType<FileExplorerToggle>();
            if (explorer == null) return;

            explorerBlocked = block;
            explorer.Block(block);
        }

        private void SetCutscene(Player player, bool cutscene)
        {
            inCutscene     = cutscene;
            cutscenePlayer = cutscene ? player : null;

            HideDuringCutscene.SetCutscene(cutscene);
            SetPlayerLocked(player, cutscene);
            SetCutsceneAnimation(player, cutscene);
        }

        private static void SetPlayerLocked(Player player, bool locked)
        {
            if (player == null) return;

            if (locked) player.SetControlEnabled(false, true);
            if (player.InputReader != null) player.InputReader.SetMoveLocked(locked);
            if (!locked) player.SetControlEnabled(true);
        }

        private static void SetCutsceneAnimation(Player player, bool cutscene)
        {
            if (player == null) return;

            var playerAnimation = player.GetComponentInChildren<PlayerAnimation>();
            if (playerAnimation != null) playerAnimation.SetCutscene(cutscene);
        }
    }
}