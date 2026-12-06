using System;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(
    fileName = "NewInventoryItemWeapon",
    menuName = "CozyHitman/Inventory/Item/Weapon")]
public class InventoryItemWeapon : InventoryItem
{
    private bool isAttacking = false;
    public bool IsAttacking
    {
        get => isAttacking;
        set
        {
            isAttacking = value;
            if (isAttacking)
            {
                // ...
            }
            else
            {
                attacksSinceStartedAttacking = 0;
            }
        }
    }
    
    [SerializeField] private AttackVariant attackVariant;
    public AttackVariant AttackVariant => attackVariant;

    [SerializeField] private float reloadTime;
    public float ReloadTime => reloadTime;
    private float currentReloadTime = 0f;
    private bool isReloading = false;

    [SerializeField] private float cooldownTime;
    public float CooldownTime => cooldownTime;
    private float currentCooldownTime = 0f;
    
    [SerializeField] private int clipSize = 10;
    public int ClipSize => clipSize;
    private int loadedAmmo = 0;
    public int LoadedAmmo => loadedAmmo;
    
    private int attacksSinceStartedAttacking = 0;
    // 0 = fully automatic
    // 1 = semi automatic
    // 3 = 3-attack burst
    // N = N-attack burst
    [SerializeField] private int maxAttacksSinceStartedAttacking = 0;

    public int MaxAttacksSinceStartedAttacking => maxAttacksSinceStartedAttacking;
    public event Action AttackPerformed;

    public void UpdateWeapon(float deltaTime, Vector3 cameraPosition, Vector3 cameraForwardDirection)
    {
        //Debug.Log($"Is attacking: {isAttacking} Is reloading: {isReloading}");
        currentCooldownTime = Mathf.Max(currentCooldownTime - deltaTime, 0f);
        if (isReloading)
        {
            currentReloadTime -= deltaTime;
            if (currentReloadTime <= 0f)
            {
                isReloading = false;
                FinishReload();
            }
        }
        else
        {
            if (
                isAttacking
                && (loadedAmmo > 0 || ClipSize <= 0)
                && (attacksSinceStartedAttacking < MaxAttacksSinceStartedAttacking || MaxAttacksSinceStartedAttacking <= 0 )
            )
            {
                if (currentCooldownTime <= 0f)
                {
                    PerformAttack(cameraPosition, cameraForwardDirection);
                    loadedAmmo = Mathf.Max(loadedAmmo - 1, 0);
                    currentCooldownTime = CooldownTime;
                    Debug.Log($"Attack performed ({attacksSinceStartedAttacking}/{MaxAttacksSinceStartedAttacking}) | Ammo: {LoadedAmmo}/{ClipSize}");
                }
            }
        }
    }

    private void PerformAttack(Vector3 origin, Vector3 direction)
    {
        AttackVariant.Attack(origin, direction);
        attacksSinceStartedAttacking++;
        AttackPerformed?.Invoke();
    }

    public void StartReload()
    {
        isReloading = true;
        IsAttacking = false;
        currentReloadTime = ReloadTime;
        Debug.Log("Starting reload");
    }
    
    private void FinishReload()
    {
        loadedAmmo = ClipSize;
        Debug.Log("Finished reload");
    }

    public void InterruptReload()
    {
        isReloading = false;
        Debug.Log("Interrupted reload");
    }
}