using System;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewInventoryItemWeapon",
    menuName = "CozyHitman/Inventory/Item/Weapon")]
public class SOInventoryItemWeapon : SOInventoryItem
{
    [SerializeField] private AttackVariant attackVariant;
    public AttackVariant AttackVariant => attackVariant;

    [Header("MVP weapon data")]
    [SerializeField] private string killMethod;

    [SerializeField, Min(0f)]
    private float noiseRadius;

    [SerializeField] private bool canBeHidden;

    [SerializeField, Min(0)]
    private int price;

    public string KillMethod => killMethod;
    public float NoiseRadius => noiseRadius;
    public bool CanBeHidden => canBeHidden;
    public int Price => price;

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

    [Header("Weapon audio")]
    [SerializeField] private AudioClip[] attackClips;
    [SerializeField] private AudioClip[] impactClips;

    public AudioClip[] AttackClips => attackClips;
    public AudioClip[] ImpactClips => impactClips;
}