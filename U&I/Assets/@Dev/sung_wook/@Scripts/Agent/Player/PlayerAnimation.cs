using System;
using UnityEngine;
using AnimatorHashDataSO = sung_wook.Utils.AnimatorHashDataSO;

namespace sung_wook
{
    public class PlayerAnimation : AbstractAgentAnimation
    {
        [Serializable]
        private class StateClip
        {
            public AnimatorHashDataSO hash;
            public AnimationClip      clip;
        }

        [Serializable]
        private struct States
        {
            public StateClip idle;
            public StateClip blink;
            public StateClip dontBlink;
            public StateClip run;
            public StateClip up;
            public StateClip down;
            public StateClip open;
            public StateClip openIdle;
            public StateClip openRun;
            public StateClip openJumpUp;
            public StateClip openJumpDown;
            public StateClip fileFire;
            public StateClip close;
            public StateClip lookUp;
            public StateClip lookUpIdle;
            public StateClip dash;
            public StateClip die;
            public StateClip linkStart;
            public StateClip linkEnd;

            public StateClip[] All => new[] 
            { 
                idle, blink, dontBlink, run, up, down, open, openIdle, openRun, openJumpUp, openJumpDown, fileFire, 
                close, lookUp, lookUpIdle, dash, die, linkStart, linkEnd 
            };
        }

        [SerializeField] private States states;

        [SerializeField] private float moveThreshold = 0.1f;
        [SerializeField] private float upThreshold   = 0.4f;
        [SerializeField] private float downThreshold = -0.1f;

        private enum LinkPhase { None, Start, End }

        private AbstractAgent owner;

        private float     moveX;
        private float     velocityY;
        private bool      blinkNext;
        private bool      explorerOpen;
        public  bool      OpenPlayed { get; private set; }
        private bool      openReady;
        public  bool      ExplorerReady
        {
            get
            {
                if (!explorerOpen) return false;
                if (openReady) return true;
                if (_animator == null || !_animator.isActiveAndEnabled || !Has(states.open)) return true;
                return OpenPlayed && !(Is(states.open) && !Finished());
            }
        }
        private bool      closePending;
        private bool      fireRequested;
        private bool      cutscene;
        private bool      dead;
        private bool      deathNotified;
        private LinkPhase linkPhase;
        private bool      linkNotified;

        private StateClip current;

        protected override void Awake()
        {
            base.Awake();
            owner = GetComponentInParent<AbstractAgent>();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            foreach (var s in states.All)
            {
                if (s == null || s.hash == null || s.clip == null) continue;
                if (s.clip.name != s.hash.AssetName)
                    Debug.LogWarning($"[PlayerAnimation] 클립이 '{s.clip.name}' 과 상태 '{s.hash.AssetName}' 이름이 다름", this);
            }
        }
#endif

        private void Update()
        {
            if (_animator == null || !_animator.isActiveAndEnabled) return;

            NotifyLinkerFinished();
            NotifyDeathFinished();

            var next = Resolve();
            if (next != null && next != current && next.hash != null)
            {
                current = next;
                _animator.Play(next.hash.HashValue, 0, 0f);
            }
        }

        private StateClip Resolve()
        {
            if (dead) return states.die;

            if (linkPhase == LinkPhase.Start) return states.linkStart;
            if (linkPhase == LinkPhase.End)   return states.linkEnd;

            if (cutscene)
            {
                if (Is(states.lookUp) && !Finished()) return states.lookUp;
                if (Is(states.lookUp) || Is(states.lookUpIdle)) return states.lookUpIdle;
                return states.lookUp;
            }

            if (owner.Dash.isDashing) return states.dash;

            if (explorerOpen)
            {
                if (fireRequested)
                {
                    fireRequested = false;
                    Restart(states.fileFire);
                    return states.fileFire;
                }
                if (Is(states.fileFire) && !Finished()) return states.fileFire;

                if (!OpenPlayed)
                {
                    OpenPlayed = true;
                    return states.open;
                }
                if (Is(states.open) && !Finished()) return states.open;

                if (velocityY > upThreshold   && Has(states.openJumpUp))   return states.openJumpUp;
                if (velocityY < downThreshold && Has(states.openJumpDown)) return states.openJumpDown;

                return Moving() ? states.openRun : states.openIdle;
            }

            if (closePending)
            {
                if (!Is(states.close)) return states.close;
                if (!Finished()) return states.close;
                closePending = false;
            }

            if (velocityY > upThreshold)   return states.up;
            if (velocityY < downThreshold) return states.down;

            if (Moving()) return states.run;

            bool idleGroup = Is(states.idle) || Is(states.blink) || Is(states.dontBlink);
            if (!idleGroup) return states.idle;
            if (!Finished()) return current;
            var after = blinkNext ? states.blink : states.dontBlink;
            Restart(after);
            return after;
        }

        private bool Moving() => moveX > moveThreshold;

        private bool Is(StateClip state) => state != null && current == state;

        private bool Has(StateClip state) => state != null && state.hash != null;

        private bool Finished()
        {
            if (current == null || current.hash == null) return true;
            var info = _animator.GetCurrentAnimatorStateInfo(0);
            return info.shortNameHash == current.hash.HashValue && info.normalizedTime >= 1f;
        }

        private void Restart(StateClip state)
        {
            if (current == state) current = null;
        }

        private void NotifyLinkerFinished()
        {
            if (linkPhase == LinkPhase.None || linkNotified || !Finished()) return;

            if (linkPhase == LinkPhase.Start && Is(states.linkStart))
            {
                linkNotified = true;
                OnStartLinkerFinished();
            }
            else if (linkPhase == LinkPhase.End && Is(states.linkEnd))
            {
                linkNotified = true;
                OnEndLinkerFinished();
            }
        }

        private void NotifyDeathFinished()
        {
            if (!dead || deathNotified) return;
            if (Has(states.die) && (!Is(states.die) || !Finished())) return;

            deathNotified = true;
            if (owner is Player player) player.FinishDeath();
        }

        public override void SetAnimatorParameter(AbstractAgent agent)
        {
            base.SetAnimatorParameter(agent);

            velocityY = agent.Movement.IsBridge && !agent.Movement.IsGrounded.Value ? agent.Movement.Rigid2D.linearVelocity.y * agent.Movement.GravitySign : 0f;

            moveX = Mathf.Abs(agent.Movement.MoveDir.x);
        }

        public override void SetBlink()
        {
            base.SetBlink();
            blinkNext = UnityEngine.Random.Range(0, 2) == 1;
        }

        public void StartLinker()
        {
            moveX = 0f;
            velocityY = 0f;
            linkPhase = LinkPhase.Start;
            linkNotified = false;
            Restart(states.linkStart);
        }

        public void EndLinker()
        {
            linkPhase = LinkPhase.End;
            linkNotified = false;
            Restart(states.linkEnd);
        }

        public void OnStartLinkerFinished()
        {
            ((Player)owner).Linker.FinishStartLinker();
        }

        public void OnEndLinkerFinished()
        {
            linkPhase = LinkPhase.None;
            ((Player)owner).Linker.FinishEndLinker();
        }

        public void CancelLinker()
        {
            if (linkPhase == LinkPhase.None) return;
            EndLinker();
        }

        public void SetExplorerOpen(bool open)
        {
            if (open == explorerOpen) return;

            explorerOpen = open;
            if (open)
            {
                OpenPlayed   = false;
                openReady    = false;
                closePending = false;
            }
            else
            {
                closePending  = OpenPlayed;
                fireRequested = false;
            }
        }

        public void OnExplorerOpenReady()
        {
            if (explorerOpen && Is(states.open)) openReady = true;
        }

        public void PlayFileFire()
        {
            if (explorerOpen) fireRequested = true;
        }

        public void SetCutscene(bool value)
        {
            cutscene = value;
        }

        public void SetDead(bool value)
        {
            dead = value;
            if (!value) deathNotified = false;
        }
    }
}