using System;
using System.Collections;
using UnityEngine;

namespace sung_wook
{
    public class Player : AbstractAgent
    {
        public PlayerInputReader InputReader {get; private set;} 
        public AgentInteraction Interaction {get; private set;}

        protected override void Awake()
        {
            base.Awake();
            
            InputReader  = GetComponent<PlayerInputReader>();
            Interaction  = GetComponent<AgentInteraction>();
        }


        protected override void Start()
        {
            base.Start();
            StartCoroutine(nameof(SetBlinkAnim));   
        }
        

        protected override void OnEnable()
        {
            base.OnEnable();
            InputReader.OnJumpPressed   += Movement.TryJump;
            InputReader.OnJumpReleased  += HandleJumpReleased;
            InputReader.OnInteraction   += Interaction.SetIsInteraction;
            InputReader.OnDashPressed   += Dash.StartDash;
        }
        
        protected override void Update()
        {
            base.Update();
            
            SetEffect();
            Movement.SetMoveDir(InputReader.moveInput); // 원래: 아래 else 블록 안에서만 실행 — 대쉬 중에도 최신 입력 갱신
            
            if (Dash.isDashing)
            {
                return;
            }
            else
            {
                // 원래: Movement.SetMoveDir(InputReader.moveInput); — 위로 이동
                InputReader.SetJumpForce(Movement.JumpForce);
                Animation.SetAnimatorParameter(this);
                Renderer.FlipX(this);
            }
        }

        protected override void FixedUpdate()
        {
            if (Movement.IsGrounded.Value)
            {
                Dash.SetMaxDashCount();
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            InputReader.OnJumpPressed   -= Movement.TryJump;
            InputReader.OnJumpReleased  -= HandleJumpReleased;
            InputReader.OnInteraction   -= Interaction.SetIsInteraction;
            InputReader.OnDashPressed   -= Dash.StartDash;
        }
        
        private void SetEffect()
        {
            bool isMoved = InputReader.moveInput.x != 0 || InputReader.moveInput.y != 0;
            Effect.OnFootStepEffect(isMoved);
        }
        private void HandleJumpReleased()
        {
            Vector2 velocity = Movement.Rigid2D.linearVelocity;
            if (velocity.y > 0)
            {
                Movement.Rigid2D.linearVelocity = new Vector2(velocity.x, velocity.y * 0.65f);
            }
        }
        private IEnumerator SetBlinkAnim()
        {
            while (true)
            {
                Animation.SetBlink();
                yield return new WaitForSeconds(2f);
            }
        }
    }
}
