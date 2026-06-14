using UnityEngine;

public class AimedSpreadPatternLogic : IBulletPattern
{
    private readonly int _bulletCount;
    private readonly float _spreadAngle;
    private readonly ProjectileProps _props;
    private readonly float _interval;
    private readonly float _angleOffset;

    private float _timer;

    public AimedSpreadPatternLogic(int bulletCount, float spreadAngle, ProjectileProps props, float fireRate, float angleOffset)
    {
        _bulletCount = Mathf.Max(1, bulletCount);
        _spreadAngle = spreadAngle;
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
        Vector2 baseDir = emitter.GetBaseDirection();
        baseDir = Quaternion.Euler(0f, 0f, _angleOffset) * baseDir;

        if (_bulletCount == 1)
        {
            emitter.Fire(baseDir, _props);
            return;
        }

        float startAngle = -_spreadAngle * 0.5f;
        float step = _spreadAngle / (_bulletCount - 1);

        for (int i = 0; i < _bulletCount; i++)
        {
            float currentAngle = startAngle + step * i;
            Vector2 dir = Quaternion.Euler(0f, 0f, currentAngle - 180) * baseDir;
            emitter.Fire(dir, _props);
        }
    }
}