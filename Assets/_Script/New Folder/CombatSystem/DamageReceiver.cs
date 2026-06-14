using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Health))]
public class DamageReceiver : MonoBehaviour, IDamageable
{
    [Header("Faction")]
    [SerializeField] private Faction faction = Faction.Neutral;

    [Header("Rules")]
    [SerializeField] private bool allowFriendlyFire = false;

    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    public void TakeDamage(DamageData data)
    {
        if (_health == null) return;

        // ❌ Ignore self
        if (data.attacker == gameObject)
        {
            Debug.Log($"{gameObject.name} ignored self damage");
            return;
        }

        // ❌ Ignore friendly fire
        if (!allowFriendlyFire && data.attackerFaction == faction)
        {
            Debug.Log($"{gameObject.name} ignored friendly fire");
            return;
        }

        Debug.Log($"{gameObject.name} RECEIVED DAMAGE: {data.amount}");

        _health.TakeDamage(data);
    }

    public Faction GetFaction()
    {
        return faction;
    }
}