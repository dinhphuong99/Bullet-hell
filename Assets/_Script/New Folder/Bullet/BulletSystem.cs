// BulletSystem.cs
using UnityEngine;

public sealed class BulletSystem : TickBehaviour
{
    [System.Serializable]
    public struct BulletData
    {
        public Vector2 previousPos;
        public Vector2 currentPos;
        public Vector2 vel;
        public float radius;
        public EntityLayer collisionMask;
        public bool active;
        public float damage;
        public Faction ownerFaction;
        public GameObject owner;
    }

    [Header("Settings")]
    [SerializeField, Min(1)] private int maxBullets = 200;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GridCollisionResolver resolver;
    [SerializeField] private float boundPadding = 2.0f;

    private BulletData[] _bullets;
    private SpriteRenderer[] _renderers;
    private Transform[] _bulletTransforms;

    private int[] _activeIndices;
    private int[] _activeIndexMap;
    private int[] _freeIndices;

    private int _activeCount;
    private int _freeCount;

    private WorldBounds _worldBounds = new WorldBounds();
    private Camera _mainCamera;

    private void Awake()
    {
        maxBullets = Mathf.Max(1, maxBullets);

        if (bulletPrefab == null)
        {
            Debug.LogError($"{nameof(BulletSystem)}: bulletPrefab is missing.", this);
            enabled = false;
            return;
        }

        _mainCamera = Camera.main;

        _bullets = new BulletData[maxBullets];
        _renderers = new SpriteRenderer[maxBullets];
        _bulletTransforms = new Transform[maxBullets];

        _activeIndices = new int[maxBullets];
        _activeIndexMap = new int[maxBullets];
        _freeIndices = new int[maxBullets];

        for (int i = 0; i < maxBullets; i++)
        {
            _activeIndexMap[i] = -1;
            _freeIndices[i] = i;

            GameObject go = Instantiate(bulletPrefab, transform);
            _bulletTransforms[i] = go.transform;
            _renderers[i] = go.GetComponent<SpriteRenderer>();
            go.SetActive(false);
        }

        _activeCount = 0;
        _freeCount = maxBullets;

        if (_mainCamera != null)
        {
            _worldBounds.UpdateBounds(_mainCamera, boundPadding);
        }
    }

    public bool Fire(
        Vector2 start,
        Vector2 dir,
        ProjectileProps props,
        EntityLayer mask,
        Faction faction,
        GameObject shooter)
    {
        if (_freeCount == 0)
        {
            EnsureFreeSlot(start);

            if (_freeCount == 0)
                return false;
        }

        int idx = _freeIndices[--_freeCount];

        Vector2 velocity = dir.sqrMagnitude > 0f ? dir.normalized * props.speed : Vector2.zero;

        _bullets[idx] = new BulletData
        {
            previousPos = start,
            currentPos = start,
            vel = velocity,
            radius = props.radius,
            collisionMask = mask,
            active = true,
            damage = props.damage,
            ownerFaction = faction,
            owner = shooter
        };

        _bulletTransforms[idx].position = start;
        ApplyVisuals(idx, props);
        _bulletTransforms[idx].gameObject.SetActive(true);

        _activeIndices[_activeCount] = idx;
        _activeIndexMap[idx] = _activeCount;
        _activeCount++;

        return true;
    }

    private void EnsureFreeSlot(Vector2 referencePos)
    {
        if (_freeCount > 0 || _activeCount <= 0)
            return;

        int farthestActiveSlot = FindFarthestActiveSlot(referencePos);
        if (farthestActiveSlot >= 0)
        {
            DeactivateBulletByActiveSlot(farthestActiveSlot);
        }
    }

    private int FindFarthestActiveSlot(Vector2 referencePos)
    {
        if (_activeCount <= 0)
            return -1;

        float maxDistSq = float.MinValue;
        int resultSlot = -1;

        for (int i = 0; i < _activeCount; i++)
        {
            int bulletIdx = _activeIndices[i];
            Vector2 delta = _bullets[bulletIdx].currentPos - referencePos;
            float distSq = delta.sqrMagnitude;

            if (distSq > maxDistSq)
            {
                maxDistSq = distSq;
                resultSlot = i;
            }
        }

        return resultSlot;
    }

    private void ApplyVisuals(int idx, ProjectileProps props)
    {
        SpriteRenderer renderer = _renderers[idx];
        if (renderer == null)
            return;

        if (props.sprite != null)
            renderer.sprite = props.sprite;

        renderer.color = (props.color == default) ? Color.white : props.color;

        if (props.material != null)
            renderer.sharedMaterial = props.material;
    }

    private void DeactivateBulletByActiveSlot(int activeSlotIndex)
    {
        if (_activeCount <= 0)
            return;

        if (activeSlotIndex < 0 || activeSlotIndex >= _activeCount)
            return;

        int bulletIdx = _activeIndices[activeSlotIndex];
        if (bulletIdx < 0 || bulletIdx >= _bullets.Length)
            return;

        BulletData bullet = _bullets[bulletIdx];
        bullet.active = false;
        _bullets[bulletIdx] = bullet;

        if (_bulletTransforms[bulletIdx] != null)
            _bulletTransforms[bulletIdx].gameObject.SetActive(false);

        int lastActiveSlot = _activeCount - 1;
        int lastBulletIdx = _activeIndices[lastActiveSlot];

        if (activeSlotIndex != lastActiveSlot)
        {
            _activeIndices[activeSlotIndex] = lastBulletIdx;
            _activeIndexMap[lastBulletIdx] = activeSlotIndex;
        }

        _activeIndexMap[bulletIdx] = -1;
        _activeCount--;

        _freeIndices[_freeCount++] = bulletIdx;
    }

    public override void OnFixedLogicTick(float fixedDeltaTime)
    {
        if (_mainCamera == null)
            _mainCamera = Camera.main;

        if (_mainCamera != null)
            _worldBounds.UpdateBounds(_mainCamera, boundPadding);

        float dt = fixedDeltaTime;

        int i = 0;
        while (i < _activeCount)
        {
            int idx = _activeIndices[i];
            BulletData bullet = _bullets[idx];

            if (!bullet.active || (_mainCamera != null && !_worldBounds.IsInBounds(bullet.currentPos)))
            {
                DeactivateBulletByActiveSlot(i);
                continue;
            }

            Vector2 startPos = bullet.currentPos;
            Vector2 velocity = bullet.vel;
            Vector2 nextPos = startPos + velocity * dt;

            if (resolver != null &&
                resolver.Resolve(
                    startPos,
                    velocity,
                    dt,
                    bullet.radius,
                    bullet.collisionMask,
                    bullet.owner,
                    bullet.ownerFaction,
                    out HitResult _,
                    out GameObject hitObj))
            {
                if (hitObj != null && hitObj.TryGetComponent(out DamageReceiver receiver))
                {
                    receiver.TakeDamage(new DamageData
                    {
                        amount = bullet.damage,
                        attacker = bullet.owner,
                        attackerFaction = bullet.ownerFaction
                    });
                }

                DeactivateBulletByActiveSlot(i);
                continue;
            }

            bullet.previousPos = startPos;
            bullet.currentPos = nextPos;
            _bullets[idx] = bullet;

            i++;
        }
    }

    public override void OnVisualUpdate(float interpolationAlpha)
    {
        float dt = CustomTime.fixedDeltaTimeFloat;
        float alphaTime = interpolationAlpha * dt;

        for (int i = 0; i < _activeCount; i++)
        {
            int idx = _activeIndices[i];
            BulletData bullet = _bullets[idx];

            if (!bullet.active)
                continue;

            Transform tr = _bulletTransforms[idx];
            if (tr == null)
                continue;

            Vector2 renderPos = bullet.currentPos + bullet.vel * alphaTime;
            tr.position = renderPos;
        }
    }
}