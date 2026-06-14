using UnityEngine;

public class WavePatternLogic : IBulletPattern
{
    private readonly float _amplitude;
    private readonly float _frequency;
    private readonly ProjectileProps _props;

    private readonly float _interval;
    private float _timer;
    private int _stepIndex;

    public WavePatternLogic(float amplitude, float frequency, ProjectileProps props, float fireRate)
    {
        _amplitude = amplitude;
        _frequency = frequency;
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
        _stepIndex = 0;
    }

    private void Execute(BulletEmitter emitter)
    {
        Vector2 baseDir = emitter.GetBaseDirection();
        float currentAngle = Mathf.Sin(_stepIndex * _frequency) * _amplitude;
        Vector2 dir = Quaternion.Euler(0f, 0f, currentAngle) * baseDir;

        emitter.Fire(dir, _props);
        _stepIndex++;
    }
}