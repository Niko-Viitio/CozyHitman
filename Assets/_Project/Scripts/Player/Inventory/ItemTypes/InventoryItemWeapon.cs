using System;
using UnityEngine;

public class InventoryItemWeapon : InventoryItem
{
    private SOInventoryItemWeapon asset;
    public SOInventoryItemWeapon Asset => asset;

    private bool isAttacking = false;
    public bool IsAttacking
    {
        get => isAttacking;
        set
        {
            isAttacking = value && IsDrawn;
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

    private bool isDrawn = true;

    public bool IsDrawn => isDrawn;
    public bool CanBeHidden => asset.CanBeHidden;

    public event Action<bool> DrawStateChanged;

    // Changes visibility and stops weapon use when hidden.
    public void SetDrawn(bool drawn)
    {
        if (!drawn && !CanBeHidden)
            return;

        if (isDrawn == drawn)
            return;

        if (!drawn)
            OnDisarmed();

        isDrawn = drawn;
        DrawStateChanged?.Invoke(isDrawn);
    }

    // Toggles drawn state for concealable weapons.
    public void ToggleDrawn()
    {
        SetDrawn(!isDrawn);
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
    public event Action<AttackResults> AttackResolved;

    // Initializes runtime weapon data from its asset.
    public InventoryItemWeapon(SOInventoryItemWeapon asset) : base(asset)
    {
        if (asset != null)
        {
            this.asset = asset;
            attackVariant = asset.AttackVariant;
            reloadTime = asset.ReloadTime;
            cooldownTime = asset.CooldownTime;
            clipSize = asset.ClipSize;
            maxAttacksSinceStartedAttacking = asset.MaxAttacksSinceStartedAttacking;
        }
    }

    // Updates attack cooldown and reload progress while drawn.
    public void UpdateWeapon(float deltaTime, Vector3 cameraPosition, Vector3 cameraForwardDirection)
    {
        if (!IsDrawn)
            return;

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

    // Performs an attack and notifies listeners of its result.
    private void PerformAttack(Vector3 origin, Vector3 direction)
    {
        AttackResults results = AttackVariant.Attack(origin, direction);

        attacksSinceStartedAttacking++;
        AttackPerformed?.Invoke();
        AttackResolved?.Invoke(results);
    }

    // Starts reloading only while the weapon is drawn.
    public void StartReload()
    {
        if (!IsDrawn)
            return;

        isReloading = true;
        IsAttacking = false;
        currentReloadTime = ReloadTime;
        Debug.Log("Starting reload");
    }

    // Refills the weapon's magazine.
    private void FinishReload()
    {
        loadedAmmo = ClipSize;
        Debug.Log("Finished reload");
    }

    // Cancels the current reload.
    public void InterruptReload()
    {
        isReloading = false;
        Debug.Log("Interrupted reload");
    }

    // Stops attacking and cancels reloading.
    public void OnDisarmed()
    {
        IsAttacking = false;
        if (IsReloading) InterruptReload();
    }
}