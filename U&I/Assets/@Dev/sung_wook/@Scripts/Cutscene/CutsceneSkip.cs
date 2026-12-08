using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using Object = UnityEngine.Object;

namespace sung_wook
{
    public static class CutsceneSkip
    {
        private const string SeenKeyPrefix = "Cutscene.Seen.";

        public static bool IsPlaying => owner != null;

        public static event Action<bool> Started;
        public static event Action       Ended;

        private static Object owner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            owner   = null;
            Started = null;
            Ended   = null;
        }

        public static void Begin(Object cutscene, string id)
        {
            if (cutscene == null) return;

            string key  = SeenKeyPrefix + id;
            bool   seen = PlayerPrefs.GetInt(key, 0) == 1;

            if (!seen)
            {
                PlayerPrefs.SetInt(key, 1);
                PlayerPrefs.Save();
            }

            owner = cutscene;
            Started?.Invoke(seen);
        }

        public static void End(Object cutscene)
        {
            if (owner == null || owner != cutscene) return;

            owner = null;
            Ended?.Invoke();
        }

        public static bool TrySkip(Object cutscene)
        {
            if (owner == null || owner != cutscene || SoundUIManager.IsPaused) return false;

            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.eKey.wasPressedThisFrame) return false;

            SoundManager.Instance.PlaySFX((int)SfxId.FilePickup);
            return true;
        }

        public static void SkipToEnd(PlayableDirector director)
        {
            if (director == null) return;

            if (director.playableGraph.IsValid())
            {
                director.time = director.duration;
                director.Evaluate();
            }

            director.Stop();

            if (director.playableAsset == null) return;

            foreach (var output in director.playableAsset.outputs)
            {
                if (output.sourceObject == null) continue;
                if (director.GetGenericBinding(output.sourceObject) is not GameObject bound) continue;

                foreach (var target in bound.GetComponentsInChildren<ICutsceneSkipTarget>())
                {
                    target.CompleteCutscene();
                }
            }
        }
    }
}
