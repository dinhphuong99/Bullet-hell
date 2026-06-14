using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct BossPhasePatternBinding
{
    [Tooltip("Phải trùng với phaseId trong BossPhaseController.")]
    public string phaseId;

    [Header("Behavior")]
    [SerializeReference] public List<BasePatternConfig> patterns;
}