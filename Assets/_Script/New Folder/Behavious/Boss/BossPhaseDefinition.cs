// BossPhaseDefinition.cs
using System;
using UnityEngine;

[Serializable]
public struct BossPhaseDefinition
{
    [Tooltip("Khóa kỹ thuật để đồng bộ với binding pattern. Không dùng tên hiển thị làm khóa.")]
    public string phaseId;

    [Tooltip("Tên hiển thị trong Inspector và log.")]
    public string phaseName;

    public PhaseTriggerMode triggerMode;

    [Header("Conditions")]
    [Range(0f, 1f)] public float healthThreshold;
    public float timeThreshold;
}