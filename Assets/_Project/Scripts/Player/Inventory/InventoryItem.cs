using System;
using UnityEngine;

public class InventoryItem
{
    private SOInventoryItem asset;
    public InventoryItem(SOInventoryItem asset)
    {
        if (asset != null)
        {
            this.asset = asset;
        }
    }

    public string DisplayName => asset.DisplayName;
    public Sprite Icon => asset.Icon;
    public GameObject HeldItemPrefab => asset.HeldItemPrefab;
}