using System;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(ParticleSystem))]
    public abstract class AbstractAgentEffect : MonoBehaviour
    {
        protected ParticleSystem                 _footStepEffect;
        protected ParticleSystem.EmissionModule  _footEmission;

        protected void Awake()
        {
            _footStepEffect = GetComponent<ParticleSystem>();
            _footEmission = _footStepEffect.emission;
        }
        
        public void OnFootStepEffect(bool isMoved)
        {
            _footEmission.rateOverTime = isMoved ? 20f : 0f;
        }
    }
}