using UnityEngine;

public enum PhaseTriggerMode
{
    HealthOnly,
    TimeOnly,
    Either
}

[System.Serializable]
public struct BossPhase
{
    [Header("Identity")]
    public string phaseName;

    [Header("Conditions")]
    public PhaseTriggerMode triggerMode;

    [Range(0f, 1f)]
    public float healthThreshold;

    public float timeThreshold;
}