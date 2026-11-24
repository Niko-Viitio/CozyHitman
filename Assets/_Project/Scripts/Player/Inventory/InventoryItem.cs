using UnityEngine;

public enum ItemCategory
{
    Weapon,
    Tool,
    Other
}

[CreateAssetMenu(
    fileName = "NewInventoryItem",
    menuName = "CozyHitman/Inventory/Item")]
public class InventoryItem : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [SerializeField] private ItemCategory category;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public ItemCategory Category => category;
}