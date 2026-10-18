using System;
using UnityEngine;

namespace sung_wook
{
    public class Agent : MonoBehaviour
    {
        public AgentInputReader InputReader {get; private set;}
        public AgentMovement    Movement    {get; private set;}
        public AgentInteraction Interaction {get; private set;}

        private void Awake()
        {
            InputReader = GetComponent<AgentInputReader>();
            Movement    = GetComponent<AgentMovement>();
            Interaction = GetComponent<AgentInteraction>();
        }

        private void OnEnable()
        {
            InputReader.OnJumpPressed += Movement.Jump;
            InputReader.OnInteraction += Interaction.SetIsInteraction;
        }
        
        private void Update()
        {
            Movement.SetMoveDir(InputReader.MoveInput);
            InputReader.SetJumpForce(Movement.JumpForce);
        }
    }
}