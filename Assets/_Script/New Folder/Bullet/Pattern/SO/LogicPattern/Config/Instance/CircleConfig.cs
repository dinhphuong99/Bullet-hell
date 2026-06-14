using System;
using UnityEngine;

[Serializable]
public class CircleConfig : BasePatternConfig
{
    [Min(1)] public int bulletCount = 8;
    public float angleOffset = 0f;

    public override IBulletPattern CreatePattern() => 
        new CirclePatternLogic(bulletCount, bulletProps, fireRate, angleOffset);
}
