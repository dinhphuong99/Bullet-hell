using System;
using UnityEngine;

[Serializable]
public class WaveConfig : BasePatternConfig
{
    public float amplitude = 30f;
    public float frequency = 0.5f;

    public override IBulletPattern CreatePattern() => 
        new WavePatternLogic(amplitude, frequency, bulletProps, fireRate);
}