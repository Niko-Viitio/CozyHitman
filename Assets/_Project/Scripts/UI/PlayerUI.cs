using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    private int health = 100;
    [SerializeField] private TextMeshProUGUI healthDisplay;

    private float stamina = 100;
    [SerializeField] private TextMeshProUGUI staminaDisplay;

    private void FixedUpdate()
    {
        AddToHealth(-1);
    }

    public void AddToHealth(int healthValue)
    {
        health += healthValue;
        health = Mathf.Max(health, 0);
        if (healthDisplay != null) healthDisplay.text = $"Health: {health.ToString("000")}";
    }

    public void AddToStamina(float staminaValue)
    {
        stamina += staminaValue;
        stamina = Mathf.Max(stamina, 0);
        if (staminaDisplay != null) staminaDisplay.text = $"Stamina: {stamina.ToString("00.00")}%";
    }
}
