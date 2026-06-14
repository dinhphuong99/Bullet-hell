using UnityEngine;

public class SpiralPatternLogic : IBulletPattern
{
    private readonly float _rotationStep;
    private readonly ProjectileProps _props;

    private readonly float _interval;
    private float _timer;
    private float _currentAngle;

    public SpiralPatternLogic(float rotationStep, ProjectileProps props, float fireRate)
    {
        _rotationStep = rotationStep;
        _props = props;
        _interval = fireRate > 0f ? 1f / fireRate : float.PositiveInfinity;
    }

    public void Tick(BulletEmitter emitter, float deltaTime)
    {
        if (_interval == float.PositiveInfinity) return;
        if (emitter == null) return;

        _timer += deltaTime;

        while (_timer >= _interval)
        {
            _timer -= _interval;
            Execute(emitter);
        }
    }

    public void Reset()
    {
        _timer = 0f;
        _currentAngle = 0f;
    }

    private void Execute(BulletEmitter emitter)
    {
        Vector2 dir = Quaternion.Euler(0f, 0f, -_currentAngle) * Vector2.up;
        emitter.Fire(dir, _props);
        _currentAngle += _rotationStep;
    }
}