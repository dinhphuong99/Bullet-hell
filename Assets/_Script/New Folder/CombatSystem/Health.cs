using UnityEngine;

[DisallowMultipleComponent]
public class Health : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool destroyOnDeath = true;

    public float CurrentHealth { get; private set; }

    [SerializeField] private float currentHealth = 0f;

    public System.Action<float, DamageData> OnDamaged;
    public System.Action OnDeath;

    private bool _isDead;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        _isDead = false;
    }

    public void TakeDamage(DamageData data)
    {
        if (_isDead) return;

        float oldHP = CurrentHealth;

        CurrentHealth -= data.amount;
        CurrentHealth = Mathf.Max(CurrentHealth, 0f);

        currentHealth = Mathf.Max(CurrentHealth, 0f);

        OnDamaged?.Invoke(data.amount, data);

        if (CurrentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (_isDead) return;
        _isDead = true;

        Debug.Log($"{gameObject.name} DIED");

        OnDeath?.Invoke();

        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }

    // tiện debug ngoài
    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
        _isDead = false;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }
}