using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageFeedback : MonoBehaviour
{
    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _health.OnDamaged += OnDamaged;
        _health.OnDeath += OnDeath;
    }

    private void OnDisable()
    {
        _health.OnDamaged -= OnDamaged;
        _health.OnDeath -= OnDeath;
    }

    private void OnDamaged(float dmg, DamageData data)
    {
        Debug.Log($"{gameObject.name} took {dmg} damage from {data.attacker}");
        
        // TODO:
        // - play hit VFX
        // - flash sprite
    }

    private void OnDeath()
    {
        Debug.Log($"{gameObject.name} died");

        // TODO:
        // - spawn explosion
        // - drop item
    }
}