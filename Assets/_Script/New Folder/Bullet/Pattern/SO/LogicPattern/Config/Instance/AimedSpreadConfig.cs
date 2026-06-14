using System;
using UnityEngine;

[Serializable]
public class AimedSpreadConfig : BasePatternConfig
{
    [Min(1)] public int bulletCount = 3;
    public float spreadAngle = 45f;
    public float angleOffset = 0f;

    public override IBulletPattern CreatePattern() => 
        new AimedSpreadPatternLogic(bulletCount, spreadAngle, bulletProps, fireRate, angleOffset);
}
