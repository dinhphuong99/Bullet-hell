using UnityEngine;

public class CirclePatternLogic : IBulletPattern
{
    private readonly int _bulletCount;
    private readonly ProjectileProps _props;
    private readonly float _interval;
    private readonly float _angleOffset;

    private float _timer;

    public CirclePatternLogic(int bulletCount, ProjectileProps props, float fireRate, float angleOffset)
    {
        _bulletCount = Mathf.Max(1, bulletCount);
        _props = props;
        _angleOffset = angleOffset;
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
    }

    private void Execute(BulletEmitter emitter)
    {
        float step = 360f / _bulletCount;

        for (int i = 0; i < _bulletCount; i++)
        {
            float angle = _angleOffset + i * step;
            Vector2 dir = Quaternion.Euler(0f, 0f, angle) * Vector2.up;
            emitter.Fire(dir, _props);
        }
    }
}