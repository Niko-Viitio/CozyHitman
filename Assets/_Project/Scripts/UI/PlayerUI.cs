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

    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private TextMeshProUGUI moneyDisplay;
    [SerializeField] private TextMeshProUGUI moneyChangeDisplay;

    public int CurrentMoney => wallet != null ? wallet.Balance : 0;

    private Coroutine stylishMoneyCoroutine;

    private void OnEnable()
    {
        if (wallet == null)
        {
            wallet = GetComponentInParent<PlayerWallet>();
        }

        if (moneyChangeDisplay != null)
        {
            moneyChangeDisplay.gameObject.SetActive(false);
        }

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

        if (stylishMoneyCoroutine != null)
        {
            StopCoroutine(stylishMoneyCoroutine);
            stylishMoneyCoroutine = null;
        }

        if (moneyChangeDisplay != null)
        {
            moneyChangeDisplay.gameObject.SetActive(false);
        }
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

        if (healthSlider != null)
        {
            healthSlider.value = (float)health / MaxHealth;
        }
    }

    public void AddToStamina(float staminaValue)
    {
        stamina += staminaValue;
        stamina = Mathf.Clamp(stamina, 0, MaxStamina);

        if (staminaSlider != null)
        {
            staminaSlider.value = stamina / MaxStamina;
        }
    }

    public void AddToStealth(float stealthValue)
    {
        currentStealth += stealthValue;
        currentStealth =
            Mathf.Clamp(currentStealth, minStealth, maxStealth);

        float fill = currentStealth / maxStealth;

        if (stealthSlider != null)
        {
            stealthSlider.value = fill;
        }

        if (stealthSliderRing != null &&
            stealthSliderRing.type == Image.Type.Filled)
        {
            stealthSliderRing.fillAmount = fill;
        }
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

    private void HandleBalanceChanged(int newBalance, int amount)
    {
        RefreshMoneyDisplay();

        if (!isActiveAndEnabled ||
            moneyChangeDisplay == null ||
            amount == 0)
        {
            return;
        }

        if (stylishMoneyCoroutine != null)
        {
            StopCoroutine(stylishMoneyCoroutine);
        }

        moneyChangeDisplay.gameObject.SetActive(true);
        moneyChangeDisplay.color =
            amount > 0 ? Color.green : Color.red;

        string sign = amount > 0 ? "+" : "-";
        moneyChangeDisplay.text =
            $"{sign}${System.Math.Abs((long)amount)}";

        stylishMoneyCoroutine =
            StartCoroutine(FadeMoneyChange());
    }

    private void RefreshMoneyDisplay()
    {
        if (wallet != null && moneyDisplay != null)
        {
            moneyDisplay.text = $"${wallet.Balance}";
        }
    }

    private IEnumerator FadeMoneyChange()
    {
        yield return new WaitForSeconds(0.05f);

        float alpha = 1f;
        Color color = moneyChangeDisplay.color;

        while (alpha > 0f)
        {
            alpha = Mathf.Max(0f, alpha - Time.deltaTime);

            moneyChangeDisplay.color =
                new Color(color.r, color.g, color.b, alpha);

            yield return null;
        }

        moneyChangeDisplay.gameObject.SetActive(false);
        stylishMoneyCoroutine = null;
    }
}