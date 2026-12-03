using System;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(ParticleSystem))]
    public abstract class AbstractAgentEffect : MonoBehaviour
    {
        protected ParticleSystem                 footStepEffect;
        protected ParticleSystem.EmissionModule  footEmission;

        protected void Awake()
        {
            footStepEffect = GetComponent<ParticleSystem>();
            footEmission = footStepEffect.emission;
        }
        
        public void OnFootStepEffect(bool isMoved)
        {
            footEmission.rateOverTime = isMoved ? 20f : 0f;
        }
    }
}