using UnityEngine;

public enum Faction { Player, Enemy, Neutral }

public struct DamageData
{
    public float amount;
    public GameObject attacker;
    public Faction attackerFaction;
}

public interface IDamageable
{
    void TakeDamage(DamageData data);
}

// THÊM MỚI: Interface cung cấp vận tốc cho hệ thống Swept Collision
public interface IMover
{
    Vector2 Velocity { get; }
}