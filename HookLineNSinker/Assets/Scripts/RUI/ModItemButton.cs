using UnityEngine;

public class ModItemButton : MonoBehaviour
{
    public ModSelectionController selectionController;
    public Sprite itemIcon;
    // 1 = bait, 2 = hook/lure. Other existing slots remain hidden until configured.
    public int itemCategory;
    [Range(0f, .9f)] public float biteWaitReduction;
    public ShopItemPurchase purchase;

    public void SelectItem()
    {
        if (selectionController != null && purchase != null && purchase.IsPurchased)
            selectionController.EquipMod(this);
    }
}
