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
            InputReader.OnJumpPressed += Movement.Jump;
            InputReader.OnInteraction += Interaction.SetIsInteraction;
        }
        
        protected override void Update()
        {
            base.Update();
            Movement.SetMoveDir(InputReader.moveInput);
            InputReader.SetJumpForce(Movement.JumpForce);
            Animation.SetAnimatorParameter(this);
            Renderer.FlipX(this);
            
            bool isMoved = InputReader.moveInput.x != 0 || InputReader.moveInput.y != 0;
            Effect.OnFootStepEffect(isMoved);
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