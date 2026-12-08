using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(PlatformEffector2D))]
    public class DropThroughPlatform : MonoBehaviour
    {
        [SerializeField] private float dropDuration       = 0.25f;
        [SerializeField] private float dropInputThreshold = 0.5f;
        [SerializeField] private bool  followGravity      = true;
        [SerializeField] private float ledgeAssistHeight  = 0.3f;

        private const float LiftSkin  = 0.02f;
        private const float FeetInset = 0.05f;
        private const float ProbeSkin = 0.005f;

        private readonly HashSet<PlayerAgent>                  riders   = new();
        private readonly HashSet<PlayerAgent>                  passers  = new();
        private readonly Dictionary<PlayerAgent, Collider2D[]> dropping = new();
        private readonly List<PlayerAgent>                     buffer   = new();
        private readonly List<Collider2D>                      surfaces = new();
        private readonly List<Collider2D>                      attached = new();
        private readonly RaycastHit2D[]                        hits     = new RaycastHit2D[8];

        private PlatformEffector2D effector;
        private float              baseRotationalOffset;
        private float              gravitySign;

        public bool IsDropping(PlayerAgent agent) => dropping.ContainsKey(agent);

        private float SurfaceSign
        {
            get
            {
                float angle = (effector.rotationalOffset + transform.eulerAngles.z) * Mathf.Deg2Rad;
                float up    = Mathf.Cos(angle);
                return Mathf.Abs(up) < 0.5f ? 0f : Mathf.Sign(up);
            }
        }

        private void Awake()
        {
            effector             = GetComponent<PlatformEffector2D>();
            baseRotationalOffset = effector.rotationalOffset;

            foreach (var c in GetComponents<Collider2D>())
            {
                if (c.usedByEffector && !c.isTrigger) surfaces.Add(c);
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();

            foreach (var pair in dropping) SetIgnore(pair.Value, false);

            dropping.Clear();
            riders.Clear();
            passers.Clear();
        }

        private void Update()
        {
            ApplyGravityDirection();

            if (riders.Count == 0) return;

            buffer.Clear();
            buffer.AddRange(riders);

            foreach (var agent in buffer)
            {
                if (agent == null) riders.Remove(agent);
                else if (WantsDrop(agent)) Drop(agent);
            }
        }

        private void FixedUpdate()
        {
            if (ledgeAssistHeight <= 0f || passers.Count == 0) return;

            ApplyGravityDirection();

            buffer.Clear();
            buffer.AddRange(passers);

            foreach (var agent in buffer)
            {
                if (agent == null) passers.Remove(agent);
                else if (!dropping.ContainsKey(agent) && TryLedgeAssist(agent)) passers.Remove(agent);
            }
        }

        public void Drop(PlayerAgent agent)
        {
            if (agent == null || dropping.ContainsKey(agent)) return;

            riders.Remove(agent);
            passers.Remove(agent);

            var bodies = GetBodies(agent);
            dropping[agent] = bodies;
            SetIgnore(bodies, true);
            agent.Movement.ReleaseGround();

            StartCoroutine(DropRoutine(agent, bodies));
        }

        private IEnumerator DropRoutine(PlayerAgent agent, Collider2D[] bodies)
        {
            yield return new WaitForSeconds(dropDuration);

            while (agent != null && IsOverlapping(bodies)) yield return null;

            SetIgnore(bodies, false);
            dropping.Remove(agent);
        }

        private bool WantsDrop(PlayerAgent agent)
        {
            return agent.Movement.IsGrounded.Value && IsHoldingDown(agent);
        }

        private bool IsHoldingDown(PlayerAgent agent)
        {
            if (!agent.CanControl || agent.InputReader == null) return false;

            return agent.InputReader.moveInput.y * agent.Movement.GravitySign <= -dropInputThreshold;
        }

        private bool TryLedgeAssist(PlayerAgent agent)
        {
            float       up   = SurfaceSign;
            Rigidbody2D body = agent.Movement.Rigid2D;

            if (up == 0f || agent.Movement.GravitySign != up) return false;
            if (body.linearVelocityY * up > 0f || IsHoldingDown(agent)) return false;
            if (!TryGetBodyBounds(body, out Bounds bounds)) return false;

            float feet = up > 0f ? bounds.min.y : bounds.max.y;
            float lift = 0f;

            foreach (var surface in surfaces)
            {
                if (surface == null || !surface.isActiveAndEnabled) continue;

                lift = Mathf.Max(lift, GetLift(surface, bounds, feet, up));
            }

            if (lift <= 0f || IsBlocked(body, up, lift)) return false;

            body.position        += new Vector2(0f, lift * up);
            body.linearVelocityY  = 0f;
            return true;
        }

        private float GetLift(Collider2D surface, Bounds bounds, float feet, float up)
        {
            float probeY = feet + ledgeAssistHeight * up;
            float left   = Mathf.Min(bounds.min.x + FeetInset, bounds.center.x);
            float right  = Mathf.Max(bounds.max.x - FeetInset, bounds.center.x);
            float lift   = 0f;

            for (int i = 0; i < 3; i++)
            {
                float x = i == 0 ? left : i == 1 ? bounds.center.x : right;

                if (!surface.OverlapPoint(new Vector2(x, feet + ProbeSkin * up))) continue;
                if (surface.OverlapPoint(new Vector2(x, probeY))) continue;

                Vector2 top = surface.ClosestPoint(new Vector2(x, probeY));

                if (Mathf.Abs(top.x - x) > FeetInset) continue;

                float gap = (top.y - feet) * up;

                if (gap > 0f && gap <= ledgeAssistHeight) lift = Mathf.Max(lift, gap + LiftSkin);
            }

            return lift;
        }

        private bool IsBlocked(Rigidbody2D body, float up, float lift)
        {
            var filter = new ContactFilter2D();
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(body.gameObject.layer));
            filter.useTriggers = false;

            int count = body.Cast(new Vector2(0f, up), filter, hits, lift);

            for (int i = 0; i < count; i++)
            {
                if (hits[i].collider != null && !surfaces.Contains(hits[i].collider)) return true;
            }

            return false;
        }

        private bool TryGetBodyBounds(Rigidbody2D body, out Bounds bounds)
        {
            bounds = default;
            bool found = false;

            body.GetAttachedColliders(attached);

            foreach (var c in attached)
            {
                if (c.isTrigger || !c.isActiveAndEnabled) continue;

                if (found) bounds.Encapsulate(c.bounds);
                else       bounds = c.bounds;

                found = true;
            }

            return found;
        }

        private void ApplyGravityDirection()
        {
            if (!followGravity) return;

            float sign = Physics2D.gravity.y > 0f ? -1f : 1f;

            if (sign == gravitySign) return;

            gravitySign               = sign;
            effector.rotationalOffset = sign > 0f ? baseRotationalOffset : baseRotationalOffset + 180f;
        }

        private static Collider2D[] GetBodies(PlayerAgent agent)
        {
            var colliders = new List<Collider2D>();
            agent.Movement.Rigid2D.GetAttachedColliders(colliders);
            colliders.RemoveAll(c => c.isTrigger);
            return colliders.ToArray();
        }

        private void SetIgnore(Collider2D[] bodies, bool ignore)
        {
            foreach (var body in bodies)
            {
                if (body == null) continue;

                foreach (var surface in surfaces)
                {
                    if (surface != null) Physics2D.IgnoreCollision(surface, body, ignore);
                }
            }
        }

        private bool IsOverlapping(Collider2D[] bodies)
        {
            foreach (var body in bodies)
            {
                if (body == null || !body.isActiveAndEnabled) continue;

                foreach (var surface in surfaces)
                {
                    if (surface == null || !surface.isActiveAndEnabled) continue;

                    ColliderDistance2D distance = body.Distance(surface);

                    if (distance.isValid && distance.isOverlapped) return true;
                }
            }

            return false;
        }

        private void OnCollisionEnter2D(Collision2D other) => Track(other);

        private void OnCollisionStay2D(Collision2D other) => Track(other);

        private void OnCollisionExit2D(Collision2D other)
        {
            if (!TryGetAgent(other, out var agent)) return;

            riders.Remove(agent);
            passers.Remove(agent);
        }

        private void Track(Collision2D other)
        {
            if (!TryGetAgent(other, out var agent) || dropping.ContainsKey(agent)) return;

            if (other.enabled)
            {
                riders.Add(agent);
                passers.Remove(agent);
            }
            else
            {
                passers.Add(agent);
            }
        }

        private static bool TryGetAgent(Collision2D other, out PlayerAgent agent)
        {
            agent = null;
            return other.rigidbody != null && other.rigidbody.TryGetComponent(out agent);
        }
    }
}
