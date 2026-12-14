using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthDisplay;
    [SerializeField] private Slider healthSlider;
    private int health = 100;
    public int MaxHealth { get; private set; }

    [SerializeField] private TextMeshProUGUI staminaDisplay;
    [SerializeField] private Slider staminaSlider;
    private float stamina = 100;
    public float MaxStamina { get; private set; }

    [SerializeField] private TextMeshProUGUI stealthDisplay;
    [SerializeField] private Slider stealthSlider;
    private float currentStealth = 1;
    private float maxStealth = 1;
    private float minStealth = 0;

    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private TextMeshProUGUI moneyDisplay;

    public int CurrentMoney => wallet != null ? wallet.Balance : 0;


    public void SetMaxHealth(int newMaxHealth)
    {
        MaxHealth = newMaxHealth;
        AddToHealth(0);
    }

    public void SetMaxStamina(float newMaxStamina)
    {
        MaxStamina = newMaxStamina;
        AddToStamina(0);
    }

    public void AddToHealth(int healthValue)
    {
        health += healthValue;
        health = Mathf.Clamp(health, 0, MaxHealth);

        if (healthDisplay != null) healthDisplay.text = $"Health: {health.ToString("000")}/{MaxHealth}";
        if (healthSlider != null) healthSlider.value = (float)health / MaxHealth;
    }

    public void AddToStamina(float staminaValue)
    {
        stamina += staminaValue;
        stamina = Mathf.Clamp(stamina, 0, MaxStamina);

        if (staminaDisplay != null) staminaDisplay.text = $"Stamina: {stamina.ToString("00.00")}/{MaxStamina.ToString("00.00")}";
        if (staminaSlider != null) staminaSlider.value = stamina / MaxStamina;
    }

    public void AddToStealth(float stealthValue)
    {
        currentStealth += stealthValue;
        currentStealth = Mathf.Clamp(currentStealth, minStealth, maxStealth);

        if (stealthDisplay != null) stealthDisplay.text = $"Stealth: {Mathf.FloorToInt(currentStealth * 100).ToString("000")}%";
        if (stealthSlider != null) stealthSlider.value = currentStealth / maxStealth;
    }

    public void ChangeMoneyAmount(int amount)
    {
        if (wallet == null)
        {
            return;
        }

        if (amount > 0)
        {
            wallet.TryAddMoney(amount);
        }
        else if (amount < 0 && amount != int.MinValue)
        {
            wallet.TrySpendMoney(-amount);
        }
    }

    private void OnEnable()
    {
        if (wallet == null)
        {
            return;
        }

        wallet.BalanceChanged += HandleBalanceChanged;
        RefreshMoneyDisplay();
    }

    private void OnDisable()
    {
        if (wallet != null)
        {
            wallet.BalanceChanged -= HandleBalanceChanged;
        }
    }

    private void HandleBalanceChanged(int newBalance, int amount)
    {
        RefreshMoneyDisplay();
    }

    private void RefreshMoneyDisplay()
    {
        if (wallet != null && moneyDisplay != null)
        {
            moneyDisplay.text = $"${wallet.Balance}";
        }
    }
    //private void Update()
    //{
    //    Keyboard keyboard = Keyboard.current;

    //    if (keyboard == null || Time.timeScale == 0f)
    //    {
    //        return;
    //    }

    //    if (keyboard.digit9Key.wasPressedThisFrame)
    //    {
    //        ChangeMoneyAmount(1);
    //    }
    //}
}
