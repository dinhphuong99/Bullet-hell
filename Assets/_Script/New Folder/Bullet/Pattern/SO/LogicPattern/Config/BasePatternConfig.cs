using System;
using UnityEngine;

[Serializable]
public abstract class BasePatternConfig
{
    [Header("Common Settings")]
    [Tooltip("Số lần kích hoạt mỗi giây. Nếu <= 0 thì pattern không bắn.")]
    public float fireRate = 1f;
    
    public ProjectileProps bulletProps;

    public abstract IBulletPattern CreatePattern();
}