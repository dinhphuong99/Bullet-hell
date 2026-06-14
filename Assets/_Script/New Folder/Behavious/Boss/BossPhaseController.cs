using System;
using System.Collections.Generic;
using UnityEngine;

public class BossPhaseController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health bossHealth;
    [SerializeField] private BossPatternController patternController;

    [Header("Phase Configuration")]
    [SerializeField] private List<BossPhase> phases = new();

    private float _bossTimer;
    private int _currentPhaseIndex = -1;

    public event Action<BossPhase> OnPhaseChanged;

    private void Start()
    {
        if (phases != null && phases.Count > 0)
        {
            TransitionToPhase(0);
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (dt <= 0f)
            return;

        _bossTimer += dt;

        CheckPhaseTransition();
    }

    private void CheckPhaseTransition()
    {
        if (phases == null || phases.Count == 0)
            return;

        int startIndex = Mathf.Max(_currentPhaseIndex + 1, 0);

        for (int i = phases.Count - 1; i >= startIndex; i--)
        {
            if (IsConditionMet(phases[i]))
            {
                TransitionToPhase(i);
                break;
            }
        }
    }

    private bool IsConditionMet(BossPhase phase)
    {
        if (bossHealth == null)
            return false;

        float maxHealth = Mathf.Max(1f, bossHealth.GetMaxHealth());
        float healthPercent = bossHealth.CurrentHealth / maxHealth;

        return phase.triggerMode switch
        {
            PhaseTriggerMode.HealthOnly =>
                healthPercent <= phase.healthThreshold,

            PhaseTriggerMode.TimeOnly =>
                _bossTimer >= phase.timeThreshold,

            PhaseTriggerMode.Either =>
                healthPercent <= phase.healthThreshold ||
                _bossTimer >= phase.timeThreshold,

            _ => false
        };
    }

    private void TransitionToPhase(int index)
    {
        if (index < 0 || index >= phases.Count)
            return;

        if (_currentPhaseIndex == index)
            return;

        _currentPhaseIndex = index;

        BossPhase currentPhase = phases[index];

        Debug.Log($"[BossPhase] Transition to: {currentPhase.phaseName}");

        patternController?.ApplyPhasePatterns(currentPhase.phaseName);

        OnPhaseChanged?.Invoke(currentPhase);
    }

    public float GetBossTime() => _bossTimer;

    public int GetCurrentPhaseIndex() => _currentPhaseIndex;

    public BossPhase GetCurrentPhase()
    {
        if (_currentPhaseIndex < 0 || _currentPhaseIndex >= phases.Count)
            return default;

        return phases[_currentPhaseIndex];
    }
}