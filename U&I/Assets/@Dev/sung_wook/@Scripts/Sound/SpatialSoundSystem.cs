using System.Collections.Generic;
using sung_wook.Utils;
using UnityEngine;

namespace sung_wook
{
    public class SpatialSoundSystem : MonoSingleton<SpatialSoundSystem>
    {
        private const float ListenerSearchInterval = 0.5f;
        private const float EndTolerance           = 0.15f;
        private const float SilentVolume           = 0.001f;
        private const int   HitCapacity            = 16;
        private const int   OneShotCapacity        = 16;

        private class Channel
        {
            public AudioSource        Source;
            public AudioLowPassFilter Filter;
            public float              Gain;
            public float              TargetGain;
            public float              Pan;
            public float              TargetPan;
            public float              Cutoff = 22000f;
            public float              TargetCutoff = 22000f;
        }

        private readonly List<SpatialSoundEmitter>                  emitters = new();
        private readonly Dictionary<SpatialSoundProfile, Channel>   channels = new();
        private readonly List<SpatialSoundProfile>                  channelKeys = new();
        private readonly List<Channel>                              oneShots = new();
        private readonly RaycastHit2D[]                             hits     = new RaycastHit2D[HitCapacity];

        private Transform listener;
        private Transform fallbackListener;
        private float     nextListenerSearch;

        public void Register(SpatialSoundEmitter emitter)
        {
            if (emitters.Contains(emitter)) return;

            emitter.InRange = false;
            emitters.Add(emitter);
            GetChannel(emitter.Profile);
        }

        public void Unregister(SpatialSoundEmitter emitter)
        {
            emitters.Remove(emitter);
        }

        public bool TryGetListener(out Vector2 position)
        {
            listener = ResolveListener();

            if (listener == null)
            {
                position = default;
                return false;
            }

            position = listener.position;
            return true;
        }

        public void PlayOneShot(SpatialSoundEmitter emitter)
        {
            if (emitter.Profile == null || !TryGetListener(out Vector2 ear)) return;

            emitter.Refresh();

            SpatialSoundProfile profile = emitter.Profile;
            Vector2             nearest = emitter.ClosestPoint(ear);
            float               gain    = profile.GainAtSqr((nearest - ear).sqrMagnitude);
            if (gain <= 0f) return;

            float visibility = MeasureVisibility(emitter, ear);
            StartOneShot(profile, gain * profile.OcclusionGain(visibility), profile.PanFor(nearest.x - ear.x), profile.CutoffFor(visibility));
        }

        public void PlayOneShotAt(SpatialSoundProfile profile, Vector2 position)
        {
            if (profile == null || !TryGetListener(out Vector2 ear)) return;

            float gain = profile.GainAtSqr((position - ear).sqrMagnitude);
            if (gain <= 0f) return;

            float visibility = IsBlocked(ear, position, null, profile) ? 0f : 1f;
            StartOneShot(profile, gain * profile.OcclusionGain(visibility), profile.PanFor(position.x - ear.x), profile.CutoffFor(visibility));
        }

        private void LateUpdate()
        {
            bool  hasEar = TryGetListener(out Vector2 ear);
            float now    = Time.unscaledTime;

            for (int i = 0; i < channelKeys.Count; i++)
                channels[channelKeys[i]].TargetGain = 0f;

            for (int i = emitters.Count - 1; i >= 0; i--)
            {
                SpatialSoundEmitter emitter = emitters[i];

                if (emitter == null)
                {
                    emitters.RemoveAt(i);
                    continue;
                }

                if (!hasEar) continue;

                emitter.Refresh();

                SpatialSoundProfile profile = emitter.Profile;
                Vector2             nearest = emitter.ClosestPoint(ear);
                float               gain    = profile.GainAtSqr((nearest - ear).sqrMagnitude);

                if (gain <= 0f)
                {
                    emitter.InRange = false;
                    continue;
                }

                if (!emitter.InRange || now >= emitter.NextOcclusionCheck)
                {
                    emitter.InRange            = true;
                    emitter.Visibility         = MeasureVisibility(emitter, ear);
                    emitter.NextOcclusionCheck = now + profile.OcclusionInterval;
                }

                float   total   = gain * profile.OcclusionGain(emitter.Visibility);
                Channel channel = GetChannel(profile);

                if (total <= channel.TargetGain) continue;

                channel.TargetGain   = total;
                channel.TargetPan    = profile.PanFor(nearest.x - ear.x);
                channel.TargetCutoff = profile.CutoffFor(emitter.Visibility);
            }

            float master = OutputVolume();
            float dt     = Time.unscaledDeltaTime;

            for (int i = 0; i < channelKeys.Count; i++)
                UpdateChannel(channelKeys[i], channels[channelKeys[i]], master, dt);
        }

        private void UpdateChannel(SpatialSoundProfile profile, Channel channel, float master, float dt)
        {
            float blend = 1f - Mathf.Exp(-profile.FadeSpeed * dt);

            channel.Gain   = Mathf.Lerp(channel.Gain, channel.TargetGain, blend);
            channel.Pan    = Mathf.Lerp(channel.Pan, channel.TargetPan, blend);
            channel.Cutoff = Mathf.Lerp(channel.Cutoff, channel.TargetCutoff, blend);

            if (channel.TargetGain <= 0f && channel.Gain < SilentVolume) channel.Gain = 0f;

            AudioSource source = channel.Source;
            source.volume                  = channel.Gain * profile.Volume * master;
            source.panStereo               = channel.Pan;
            channel.Filter.cutoffFrequency = channel.Cutoff;

            if (channel.Gain > 0f)
            {
                if (source.isPlaying) return;

                if (source.clip == null) source.clip = FindClip(profile);
                if (source.clip != null) source.Play();
            }
            else if (source.isPlaying)
            {
                source.Stop();
            }
        }

        private float MeasureVisibility(SpatialSoundEmitter emitter, Vector2 ear)
        {
            SpatialSoundProfile profile  = emitter.Profile;
            float               rangeSqr = profile.MaxDistanceSqr;
            int                 tested   = 0;
            int                 clear    = 0;

            for (int i = 0; i < emitter.SampleCount; i++)
            {
                Vector2 sample = emitter.GetSample(i);

                if ((sample - ear).sqrMagnitude > rangeSqr)
                {
                    emitter.SetSampleClear(i, false);
                    continue;
                }

                bool open = !IsBlocked(ear, sample, emitter.transform, profile);
                emitter.SetSampleClear(i, open);

                tested++;
                if (open) clear++;
            }

            if (tested > 0) return clear / (float)tested;

            return IsBlocked(ear, emitter.ClosestPoint(ear), emitter.transform, profile) ? 0f : 1f;
        }

        private bool IsBlocked(Vector2 from, Vector2 to, Transform source, SpatialSoundProfile profile)
        {
            float length = Vector2.Distance(from, to);
            if (length <= EndTolerance) return false;

            int count = Physics2D.Linecast(from, to, profile.OccluderFilter, hits);

            for (int i = 0; i < count; i++)
            {
                RaycastHit2D hit = hits[i];

                if (hit.distance >= length - EndTolerance) continue;

                Transform hitTransform = hit.collider.transform;
                if (source != null && hitTransform.IsChildOf(source)) continue;
                if (listener != null && hitTransform.IsChildOf(listener)) continue;

                return true;
            }

            return false;
        }

        private void StartOneShot(SpatialSoundProfile profile, float gain, float pan, float cutoff)
        {
            AudioClip clip = FindClip(profile);
            if (clip == null) return;

            Channel channel = null;

            for (int i = 0; i < oneShots.Count; i++)
            {
                if (oneShots[i].Source.isPlaying) continue;

                channel = oneShots[i];
                break;
            }

            if (channel == null)
            {
                if (oneShots.Count >= OneShotCapacity) return;

                channel = CreateChannel("Spatial OneShot " + oneShots.Count, false);
                oneShots.Add(channel);
            }

            channel.Source.clip            = clip;
            channel.Source.volume          = gain * profile.Volume * OutputVolume();
            channel.Source.panStereo       = pan;
            channel.Filter.cutoffFrequency = cutoff;
            channel.Source.Play();
        }

        private Channel GetChannel(SpatialSoundProfile profile)
        {
            if (channels.TryGetValue(profile, out Channel channel)) return channel;

            channel = CreateChannel("Spatial " + profile.name, true);
            channels.Add(profile, channel);
            channelKeys.Add(profile);

            return channel;
        }

        private Channel CreateChannel(string label, bool loop)
        {
            GameObject child = new GameObject(label);
            child.transform.SetParent(transform, false);

            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake  = false;
            source.loop         = loop;
            source.spatialBlend = 0f;
            source.volume       = 0f;

            return new Channel
            {
                Source = source,
                Filter = child.AddComponent<AudioLowPassFilter>()
            };
        }

        private Transform ResolveListener()
        {
            if (SpatialSoundListener.Current != null) return SpatialSoundListener.Current.transform;
            if (fallbackListener != null) return fallbackListener;
            if (Time.unscaledTime < nextListenerSearch) return null;

            nextListenerSearch = Time.unscaledTime + ListenerSearchInterval;

            Player player = FindAnyObjectByType<Player>();
            fallbackListener = player != null ? player.transform : null;

            return fallbackListener;
        }

        private static AudioClip FindClip(SpatialSoundProfile profile)
        {
            return SoundManager.Instance.GetSFXClip(profile.Sfx);
        }

        private static float OutputVolume()
        {
            if (!SoundManager.HasInstance) return 1f;

            SoundManager manager = SoundManager.Instance;
            return manager._FXVol * manager._MasterVol;
        }
    }
}
