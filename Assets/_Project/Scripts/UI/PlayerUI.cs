using System.Collections;
using TMPro;
using UnityEngine;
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
    public int CurrentMoney { get; private set; }
    private Coroutine stylishMoneyCoroutine;


    private void Awake()
    {
        CurrentMoney = money;
    }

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
        moneyChangeDisplay.gameObject.SetActive(true);
        moneyChangeDisplay.color = (amount <= 0) ? Color.red : Color.green;
        moneyChangeDisplay.text = ((amount < 0) ? "-" : (amount > 0) ? "+" : "") + $"${Mathf.Abs(amount).ToString()}";

        if (stylishMoneyCoroutine != null)
            StopCoroutine(stylishMoneyCoroutine);

        stylishMoneyCoroutine = StartCoroutine(AddMoneyStylishly(amount));

        money += amount;
        if (moneyDisplay != null) moneyDisplay.text = ((money < 0) ? "-" : "") + $"${Mathf.Abs(money).ToString()}";
        CurrentMoney = money;
    }

    private IEnumerator AddMoneyStylishly(int amount)
    {
        yield return new WaitForSeconds(0.05f);
        float alpha = 1;
        Color currentColor = moneyChangeDisplay.color;

        while (moneyChangeDisplay.color.a > 0)
        {
            alpha -= Time.fixedDeltaTime;
            moneyChangeDisplay.color = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);

            yield return new WaitForFixedUpdate();
        }

        moneyChangeDisplay.gameObject.SetActive(false);
    }
}
