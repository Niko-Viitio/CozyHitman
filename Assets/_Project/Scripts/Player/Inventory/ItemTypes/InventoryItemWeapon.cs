using System;
using UnityEngine;

public class InventoryItemWeapon : InventoryItem
{
    private SOInventoryItemWeapon asset;
    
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
    
    private AttackVariant attackVariant;
    public AttackVariant AttackVariant => attackVariant;

    private float reloadTime;
    public float ReloadTime => reloadTime;
    private float currentReloadTime = 0f;
    public float CurrentReloadTime => currentReloadTime;
    private bool isReloading = false;
    public bool IsReloading => isReloading;

    private float cooldownTime;
    public float CooldownTime => cooldownTime;
    private float currentCooldownTime = 0f;
    
    private int clipSize;
    public int ClipSize => clipSize;
    private int loadedAmmo = 0;
    public int LoadedAmmo => loadedAmmo;
    private int attacksSinceStartedAttacking = 0;
    private int maxAttacksSinceStartedAttacking;
    public int MaxAttacksSinceStartedAttacking => maxAttacksSinceStartedAttacking;
    public event Action AttackPerformed;

    public InventoryItemWeapon(SOInventoryItemWeapon asset) : base(asset)
    {
        if (asset != null)
        {
            attackVariant = asset.AttackVariant;
            reloadTime = asset.ReloadTime;
            cooldownTime = asset.CooldownTime;
            clipSize = asset.ClipSize;
            maxAttacksSinceStartedAttacking = asset.MaxAttacksSinceStartedAttacking;
        }
    }
    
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

    public void OnDisarmed()
    {
        IsAttacking = false;
        if (IsReloading) InterruptReload();
    }
}