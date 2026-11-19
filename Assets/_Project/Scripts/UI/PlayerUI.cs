using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    private int health;
    [SerializeField] private TextMeshPro healthDisplay;

    private float stamina;
    [SerializeField] private TextMeshPro staminaDisplay;

    public void AddToHealth(int healthValue)
    {
        health += healthValue;
        if (healthDisplay != null) healthDisplay.text = health.ToString();
    }

    public void AddToStamina(float staminaValue)
    {
        stamina += staminaValue;
        if (staminaDisplay != null) staminaDisplay.text = stamina.ToString();
    }
}
