using UnityEngine;

[CreateAssetMenu(
    fileName = "NewInventoryItem",
    menuName = "CozyHitman/Inventory/Item/Generic")]
public class SOInventoryItem : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Sprite icon;
    [SerializeField] private GameObject heldItemPrefab;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public GameObject HeldItemPrefab => heldItemPrefab;
}