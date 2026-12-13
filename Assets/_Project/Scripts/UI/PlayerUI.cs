using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    private int health = 100;
    public int MaxHealth { get; private set; }

    [SerializeField] private Slider staminaSlider;
    private float stamina = 100;
    public float MaxStamina { get; private set; }

    [SerializeField] private Slider stealthSlider;
    [SerializeField] private Image stealthSliderRing;
    private float currentStealth = 1;
    private float maxStealth = 1;
    private float minStealth = 0;

    [SerializeField] private TextMeshProUGUI moneyDisplay;
    [SerializeField] private TextMeshProUGUI moneyChangeDisplay;
    private int money = 100;
    private int moneyChange = 0;
    public int CurrentMoney { get; private set; }
    private Coroutine stylishMoneyCoroutine;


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

        if (healthSlider != null) healthSlider.value = (float)health / MaxHealth;
    }

    public void AddToStamina(float staminaValue)
    {
        stamina += staminaValue;
        stamina = Mathf.Clamp(stamina, 0, MaxStamina);

        if (staminaSlider != null) staminaSlider.value = stamina / MaxStamina;
    }

    public void AddToStealth(float stealthValue)
    {
        currentStealth += stealthValue;
        currentStealth = Mathf.Clamp(currentStealth, minStealth, maxStealth);

        if (stealthSlider != null) stealthSlider.value = currentStealth / maxStealth;
        if (stealthSliderRing != null)
        {
            if (stealthSliderRing.type == Image.Type.Filled) stealthSliderRing.fillAmount = currentStealth / maxStealth;
        }
    }

    //Positive for increasing, negative for decreasing
    public void ChangeMoneyAmount(int amount)
    {
        moneyChange += amount;
        moneyChangeDisplay.gameObject.SetActive(true);
        moneyChangeDisplay.color = (moneyChange <= 0) ? Color.red : Color.green;
        moneyChangeDisplay.text = ((moneyChange < 0) ? "-" : (moneyChange > 0) ? "+" : "") + $"${Mathf.Abs(moneyChange).ToString()}";

        if (stylishMoneyCoroutine != null)
            StopCoroutine(stylishMoneyCoroutine);

        stylishMoneyCoroutine = StartCoroutine(AddMoneyStylishly(moneyChange));
    }

    private IEnumerator AddMoneyStylishly(int amount)
    {
        int multiplier = 1;
        if (amount != 0)
            multiplier = amount / Mathf.Abs(amount);
        yield return new WaitForSeconds(1);

        while (Mathf.Abs(moneyChange) > 0)
        {
            money += (int)Mathf.Pow(10, Mathf.Abs(moneyChange).ToString().Length - 1) * multiplier;
            moneyChange -= (int)Mathf.Pow(10, Mathf.Abs(moneyChange).ToString().Length - 1) * multiplier;
            CurrentMoney = money;

            if (moneyDisplay != null) moneyDisplay.text = ((money < 0) ? "-" : "") + $"${Mathf.Abs(money).ToString()}";
            moneyChangeDisplay.text = ((moneyChange < 0) ? "-" : (moneyChange > 0) ? "+" : "") + $"${Mathf.Abs(moneyChange).ToString()}";

            yield return new WaitForSeconds(0.05f);
        }

        moneyChangeDisplay.gameObject.SetActive(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || Time.timeScale == 0f)
        {
            return;
        }

        if (keyboard.digit9Key.wasPressedThisFrame)
        {
            ChangeMoneyAmount(10);
        }
        if (keyboard.digit0Key.wasPressedThisFrame)
        {
            ChangeMoneyAmount(-10);
        }
    }
}
