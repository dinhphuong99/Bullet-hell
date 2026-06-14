// PatternController.cs
using System.Collections.Generic;
using UnityEngine;

public sealed class PatternController : TickBehaviour
{
    [SerializeField] private BulletEmitter emitter;

    private bool _isFiring = true;
    private readonly List<IBulletPattern> _activePatterns = new();

    public override void OnFixedLogicTick(float fixedDeltaTime)
    {
        if (!_isFiring)
            return;

        if (emitter == null || _activePatterns.Count == 0)
            return;

        for (int i = 0; i < _activePatterns.Count; i++)
        {
            _activePatterns[i].Tick(emitter, fixedDeltaTime);
        }
    }

    public override void OnVisualUpdate(float interpolationAlpha)
    {
    }

    public void SetPatterns(List<BasePatternConfig> configs)
    {
        _activePatterns.Clear();

        if (configs == null || configs.Count == 0)
            return;

        for (int i = 0; i < configs.Count; i++)
        {
            BasePatternConfig config = configs[i];
            if (config == null)
            {
                Debug.LogWarning($"[{nameof(PatternController)}] PatternConfig at index {i} is null.", this);
                continue;
            }

            IBulletPattern pattern = config.CreatePattern();
            if (pattern == null)
            {
                Debug.LogWarning($"[{nameof(PatternController)}] PatternConfig at index {i} returned null pattern.", this);
                continue;
            }

            pattern.Reset();
            _activePatterns.Add(pattern);
        }
    }

    public void SetFiring(bool isFiring)
    {
        _isFiring = isFiring;
    }

    public void ClearAllPatterns()
    {
        _activePatterns.Clear();
    }
}