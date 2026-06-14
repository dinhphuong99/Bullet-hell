using UnityEngine;

public class BulletEmitter : MonoBehaviour
{
    public enum ControlMode { Manual, Auto }

    [Header("General Settings")]
    [SerializeField] private ControlMode controlMode = ControlMode.Auto;
    [SerializeField] private BulletSystem bulletSystem;
    [SerializeField] private Transform firePoint;

    [Header("Faction & Targeting")]
    [SerializeField] private EntityLayer targetMask = EntityLayer.Enemy;
    [SerializeField] private Faction faction = Faction.Player;
    [SerializeField] private Transform target;

    private void Start()
    {
        if (bulletSystem == null)
            bulletSystem = Object.FindFirstObjectByType<BulletSystem>();

        if (firePoint == null)
            firePoint = transform;
    }

    // Nhận thêm ProjectileProps từ Pattern
    public void Fire(Vector2 direction, ProjectileProps props)
    {
        if (bulletSystem == null) return;

        bulletSystem.Fire(
            firePoint.position,
            direction.normalized,
            props,          // Truyền trọn bộ thông số đạn
            targetMask,
            faction,
            gameObject
        );
    }

    public Vector2 GetBaseDirection()
    {
        if (target != null)
            return (target.position - firePoint.position).normalized;

        if (controlMode == ControlMode.Manual)
        {
            Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            return ((Vector2)mouse - (Vector2)firePoint.position).normalized;
        }

        return firePoint.up;
    }

    public Vector2 GetFirePosition() => firePoint.position;
}