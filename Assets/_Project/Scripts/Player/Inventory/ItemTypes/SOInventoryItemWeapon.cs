using System;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewInventoryItemWeapon",
    menuName = "CozyHitman/Inventory/Item/Weapon")]
public class SOInventoryItemWeapon : SOInventoryItem
{
    [SerializeField] private AttackVariant attackVariant;
    public AttackVariant AttackVariant => attackVariant;

    [SerializeField] private float reloadTime;
    public float ReloadTime => reloadTime;

    [SerializeField] private float cooldownTime;
    public float CooldownTime => cooldownTime;
    
    [SerializeField] private int clipSize = 10;
    public int ClipSize => clipSize;
    
    // 0 = fully automatic
    // 1 = semi-automatic
    // 3 = 3-attack burst
    // N = N-attack burst
    [SerializeField] private int maxAttacksSinceStartedAttacking = 0;
    public int MaxAttacksSinceStartedAttacking => maxAttacksSinceStartedAttacking;
}