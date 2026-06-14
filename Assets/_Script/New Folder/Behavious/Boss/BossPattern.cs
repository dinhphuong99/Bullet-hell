using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct BossPattern
{
    [Header("Identity")]
    public string phaseName;

    [Header("Behavior")]
    [SerializeReference]
    public List<BasePatternConfig> patterns;
}