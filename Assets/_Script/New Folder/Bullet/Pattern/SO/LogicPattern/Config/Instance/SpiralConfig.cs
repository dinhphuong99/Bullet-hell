using System;

[Serializable]
public class SpiralConfig : BasePatternConfig
{
    public float rotationStep = 10f;

    public override IBulletPattern CreatePattern() => 
        new SpiralPatternLogic(rotationStep, bulletProps, fireRate);
}