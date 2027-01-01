using System;
using UnityEngine;
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(InputHandler))]

public class PlayerController : MonoBehaviour, IDamageable
{

    [SerializeField] private PlayerUI playerUi;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private CameraController playerCamera;
    //set values for player walk and run speeds
    [Header("Movement speed settings")]
    [SerializeField] private float walkSpeed = 4.0f;
    [SerializeField] private float runSpeed = 9.0f;

    //set values for player crouch system
    [Header("Crouch settings")]
    [SerializeField] private float crouchSpeed = 2.0f;
    [SerializeField] private float crouchHeight = 1.0f;
    //which layers to detect for CanStandUp function
    [SerializeField] private LayerMask ceilingCheckMask = ~0;

    private bool isCrouching = false;
    private float standingHeight;
    private Vector3 standingCenter;
    private readonly Collider[] ceilingHits = new Collider[8];

    //set values for stamina system
    [Header("Stamina settings")]
    [SerializeField] private float maxStamina = 100.0f;
    [SerializeField] private float staminaDrainPerSecond = 10.0f;
    [SerializeField] private float staminaRecoveryPerSecond = 5.0f;
    [SerializeField] private float stamina = 100.0f;
    [SerializeField] private bool exhausted = false;

    //set values for health
    [Header("Health settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float health = 100.0f;
    public event System.Action<HitData> HasDied;
    private bool isDead = false;
    public event Action<float> GroundDistanceMoved;
    public bool IsRunning =>
    !isCrouching && Mathf.Approximately(currentMoveSpeed, runSpeed);

    [Header("Jump settings")]
    //set values for jump force and gravity 
    [SerializeField] private float jumpForce = 8.0f;
    [SerializeField] private float gravity = 20.0f;

    private CharacterController characterController;
    private InputHandler inputHandler;
    private bool jumpRequested;
    private float currentMoveSpeed;
    private Vector3 moveDirection = Vector3.zero;
    // Either inventory.SelectedItem, if it's weapon, or null if not.
    // Used only in OnInventorySelectedItemChanged for proper event subscription.
    private InventoryItemWeapon selectedWeapon;

    // Initializes player components, health and movement settings.
    private void Awake()
    {
        playerUi.SetMaxHealth(maxHealth);
        playerUi.SetMaxStamina(maxStamina);
        playerUi.AddToStealth(0);
        characterController = GetComponent<CharacterController>();
        inputHandler = GetComponent<InputHandler>();
        //get characterController height and center for crouch purposes
        standingHeight = characterController.height;
        standingCenter = characterController.center;
        //initialize values just in case weird awakes
        currentMoveSpeed = walkSpeed;
        stamina = maxStamina;
    }


    // Subscribes to player input and synchronizes the selected weapon.
    private void OnEnable()
    {
        inputHandler.JumpRequested += OnJumpRequested;
        inputHandler.AttackStateChanged += OnAttackStateChanged;
        inputHandler.ReloadRequested += OnReloadRequested;
        inputHandler.ToggleWeaponRequested += OnToggleWeaponRequested;

        if (inventory != null)
        {
            inventory.SelectedItemChanged += OnInventorySelectedItemChanged;
            OnInventorySelectedItemChanged(inventory.SelectedItem);
        }
    }

    // Unsubscribes from input and stops the selected weapon.
    private void OnDisable()
    {
        inputHandler.JumpRequested -= OnJumpRequested;
        inputHandler.AttackStateChanged -= OnAttackStateChanged;
        inputHandler.ReloadRequested -= OnReloadRequested;
        inputHandler.ToggleWeaponRequested -= OnToggleWeaponRequested;

        if (inventory != null)
        {
            inventory.SelectedItemChanged -= OnInventorySelectedItemChanged;
        }

        selectedWeapon?.OnDisarmed();
    }

    // Updates movement, stamina and the selected weapon.
    void Update()
    {
        if (!characterController.isGrounded)
        {
            jumpRequested = false;
        }
        if (exhausted && stamina >= 20.0f)
        {
            exhausted = false;
        }

        //set movement type based on input, priority crouch > sprint > walk
        if (inputHandler.IsCrouching)
        {
            Crouch();

        } else if (!isCrouching || CanStandUp() )
        {
            StandUp();
        }

        if (!isCrouching && inputHandler.IsSprinting && !exhausted)
        {
            currentMoveSpeed = runSpeed;
            stamina -= staminaDrainPerSecond*Time.deltaTime;
            playerUi.AddToStamina(-staminaDrainPerSecond * Time.deltaTime);

            //if player sprints to 0 stamina, set exhaust flag which locks sprinting until stamina >= 20 
            if (stamina <= 0.1f)
            {
                exhausted = true;
            }
        }
        else
        {
            currentMoveSpeed = walkSpeed;
            stamina += staminaRecoveryPerSecond * Time.deltaTime;
            playerUi.AddToStamina(staminaDrainPerSecond * Time.deltaTime);

        }
        stamina = Mathf.Clamp(stamina, 0.0f, maxStamina);

        HandleMovement(inputHandler.Move);

        if (inventory?.SelectedItem is InventoryItemWeapon weapon)
        {
            weapon.UpdateWeapon(Time.deltaTime, playerCamera.transform.position, playerCamera.transform.forward);
        }
    }

    // Applies movement and reports distance travelled along the ground.
    private void HandleMovement(Vector2 moveInput)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;

        Vector2 newSpeed = new (moveInput.y * currentMoveSpeed, moveInput.x * currentMoveSpeed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);

        moveDirection.y = (jumpRequested && characterController.isGrounded ? jumpForce : oldY);

        //while player airborne, apply gravity
        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        Vector3 positionBeforeMove = transform.position;
        bool wasGrounded = characterController.isGrounded;

        characterController.Move(moveDirection * Time.deltaTime);

        if (wasGrounded &&
            characterController.isGrounded &&
            moveInput.sqrMagnitude > 0.01f)
        {
            Vector3 displacement = transform.position - positionBeforeMove;
            displacement.y = 0f;

            float distance = displacement.magnitude;

            if (distance > 0.001f)
            {
                GroundDistanceMoved?.Invoke(distance);
            }
        }
    }

    // Lowers the character capsule for crouching.
    private void Crouch()
    {
        if (isCrouching)
        {
            //early return save compute
            return;
        }

        isCrouching = true;
        currentMoveSpeed = crouchSpeed;



        characterController.height = crouchHeight;
        characterController.center = standingCenter - Vector3.up * ((standingHeight - crouchHeight) * 0.5f);
    }

    // Restores the standing capsule dimensions.
    private void StandUp()
    {
        if (!isCrouching)
        {
            //early return save compute
            return;
        }

        isCrouching = false;
        currentMoveSpeed = walkSpeed;
        characterController.height = standingHeight;
        characterController.center = standingCenter;

    }

    // Checks whether there is enough space to stand.
    private bool CanStandUp()
    {
        float radius = characterController.radius;
        float halfHeight = standingHeight * 0.5f;

        Vector3 standingWorldCenter = transform.TransformPoint(standingCenter);
        Vector3 bottom = standingWorldCenter - transform.up * (halfHeight - radius);
        Vector3 top = standingWorldCenter + transform.up * (halfHeight - radius);

        int hitCount = Physics.OverlapCapsuleNonAlloc(
            bottom,
            top,
            radius,
            ceilingHits,
            ceilingCheckMask,
            QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = ceilingHits[i];
            //ignore hits of player or playerChild
            if (hit == characterController || hit.transform.IsChildOf(transform))
            {
                continue;
            }
            return false;
        }
        return true;
    }

    // Queues a jump for the movement update.
    private void OnJumpRequested()
    {
        jumpRequested = true;
    }

    // Updates the selected weapon's attack state.
    private void OnAttackStateChanged(bool state)
    {
        if (inventory?.SelectedItem is InventoryItemWeapon weapon)
        {
            weapon.IsAttacking = state;
        }
    }

    // Requests a reload for the selected weapon.
    private void OnReloadRequested()
    {
        if (inventory?.SelectedItem is InventoryItemWeapon weapon)
        {
            weapon.StartReload();
        }
    }

    // Switches weapon subscriptions and stops the previous weapon.
    private void OnInventorySelectedItemChanged(InventoryItem item)
    {
        // stop using current weapon
        if (selectedWeapon != null)
        {
            selectedWeapon.AttackPerformed -= OnWeaponAttackPerformed;
            selectedWeapon.OnDisarmed();
        }
        // try to switch to a new one
        if (item is InventoryItemWeapon weapon)
        {
            selectedWeapon = weapon;
            selectedWeapon.AttackPerformed += OnWeaponAttackPerformed;
        }
        else
        {
            selectedWeapon = null;
        }
    }

    // Alerts NPCs when the selected weapon attacks.
    private void OnWeaponAttackPerformed()
    {
        foreach (NPC.NonPlayableCharacter npc in NPC.NPCManager.Instance.GetAllInstances())
        {
            npc.Scare(gameObject);
        }
    }

    // Applies incoming damage and raises the death event once.
    public void TakeHit(HitData hitData)
    {
        if (isDead)
        {
            return;
        }

        health -= hitData.inflictedDamage;
        playerUi.AddToHealth((int)-hitData.inflictedDamage);

        if (health <= 0)
        {
            isDead = true;
            HasDied?.Invoke(hitData);

            //TODO what being dead means
            Debug.Log("Player has died, now what?");
        }
    }

    // Toggles the selected weapon while gameplay is running.
    private void OnToggleWeaponRequested()
    {
        if (Time.timeScale == 0f)
            return;

        if (inventory?.SelectedItem is InventoryItemWeapon weapon)
        {
            weapon.ToggleDrawn();
        }
    }
}
