using UnityEngine;

public partial class BuildingConstruction
{
    #region Front Effect
    private void BeginFrontEffect()
    {
        if (frontEffectPrefab == null) return;

        if (_frontEffect == null)
        {
            _frontEffect        = Instantiate(frontEffectPrefab);
            _frontEffect.name   = $"{frontEffectPrefab.name} ({name})";
            _frontEffectHandler = _frontEffect.GetComponentInChildren<IConstructionFrontEffect>();
            _frontParticle      = _frontEffectHandler == null ? _frontEffect.GetComponentInChildren<ParticleSystem>() : null;
        }

        if (!_effectPlaying)
        {
            _effectPlaying = true;
            _frontEffectHandler?.Begin(targetRenderers.Length > 0 ? targetRenderers[0] : null);
            if (_frontParticle != null) _frontParticle.Play();
        }

        UpdateFrontEffect();
    }

    private void UpdateFrontEffect()
    {
        if (!_effectPlaying) return;

        var front = GetFrontPosition();
        _frontEffectHandler?.SetFront(front);
        if (_frontParticle != null) _frontParticle.transform.position = front;
    }

    private void EndFrontEffect()
    {
        if (!_effectPlaying) return;
        _effectPlaying = false;

        _frontEffectHandler?.End(_effectBounds);
        if (_frontParticle != null) _frontParticle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private Vector3 GetFrontPosition()
    {
        float segments = _runtimeMaterial != null ? Mathf.Max(1f, Mathf.Round(_runtimeMaterial.GetFloat(SegmentsId))) : 1f;
        float p        = Mathf.Clamp01(progressCurve.Evaluate(_progress));
        float scaled   = p * segments;
        int   column   = Mathf.Min(Mathf.FloorToInt(scaled), (int)segments - 1);
        float fill     = Mathf.Clamp01(scaled - column);
        bool  upward   = column % 2 == 0;

        var min  = _effectBounds.min;
        var size = _effectBounds.size;
        return new Vector3(
            min.x + (column + 0.5f) / segments * size.x,
            min.y + (upward ? fill : 1f - fill) * size.y,
            transform.position.z);
    }

    #endregion
}
