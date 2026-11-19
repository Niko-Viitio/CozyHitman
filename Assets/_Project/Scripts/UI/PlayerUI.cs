using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthDisplay;
    [SerializeField] private Slider healthSlider;
    private int health = 100;
    public int MaxHealth { get; set; }

    [SerializeField] private TextMeshProUGUI staminaDisplay;
    [SerializeField] private Slider staminaSlider;
    private float stamina = 100;
    public float MaxStamina { get; set; }

    private void Awake()
    {
        SetMaxHealth(health);
        SetMaxStamina(stamina);
    }

    private void FixedUpdate()
    {
        AddToHealth(-1);
        AddToStamina(-Time.fixedDeltaTime * 10);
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
        health = Mathf.Max(health, 0);

        if (healthDisplay != null) healthDisplay.text = $"Health: {health.ToString("000")}/{MaxHealth}";
        if (healthSlider != null) healthSlider.value = (float)health / MaxHealth;
    }

    public void AddToStamina(float staminaValue)
    {
        stamina += staminaValue;
        stamina = Mathf.Max(stamina, 0);

        if (staminaDisplay != null) staminaDisplay.text = $"Stamina: {stamina.ToString("00.00")}/{MaxStamina.ToString("00.00")}";
        if (staminaSlider != null) staminaSlider.value = stamina / MaxStamina;
    }
}
