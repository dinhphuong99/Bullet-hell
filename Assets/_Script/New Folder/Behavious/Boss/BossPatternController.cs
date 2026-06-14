using System.Collections.Generic;
using UnityEngine;

public class BossPatternController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PatternController patternController;

    [Header("Pattern Database")]
    [SerializeField] private List<BossPattern> phasePatterns = new();

    private readonly Dictionary<string, BossPattern> _patternMap = new();

    private void Awake()
    {
        BuildPatternMap();
    }

    private void BuildPatternMap()
    {
        _patternMap.Clear();

        if (phasePatterns == null)
            return;

        foreach (BossPattern pattern in phasePatterns)
        {
            if (string.IsNullOrWhiteSpace(pattern.phaseName))
                continue;

            _patternMap[pattern.phaseName] = pattern;
        }
    }

    public void ApplyPhasePatterns(string phaseName)
    {
        if (patternController == null)
            return;

        if (_patternMap.TryGetValue(phaseName, out BossPattern patternData))
        {
            patternController.SetPatterns(patternData.patterns);
        }
        else
        {
            Debug.LogWarning($"No BossPattern found for phase: {phaseName}");
        }
    }
}