using UnityEngine;
using UnityEngine.UI;

public class ModSelectionController : MonoBehaviour
{
    public GameObject modSelectionPanel;
    public Image baitSlotIcon;
    public Image hookSlotIcon;
    public MainSystem mainSystem;
    private Image activeSlotIcon;
    private int activeCategory;

    public void OpenBaitSelection() { OpenSelection(1, baitSlotIcon); }
    public void OpenHookSelection() { OpenSelection(2, hookSlotIcon); }

    private void OpenSelection(int category, Image slot)
    {
        if (modSelectionPanel == null) { Debug.LogWarning("Mod selection panel is not assigned."); return; }
        activeCategory = category;
        activeSlotIcon = slot;
        if (mainSystem == null)
        {
            GameObject systemObject = GameObject.Find("MainSystem");
            if (systemObject != null) mainSystem = systemObject.GetComponent<MainSystem>();
        }

        // The RUI (1) buttons live inside grid wrappers. Their old offsets push
        // the icons out of those wrappers and beyond the masked viewport.
        ShopItemDisplayData[] shopItems = transform.root.GetComponentsInChildren<ShopItemDisplayData>(true);
        foreach (ModItemButton item in modSelectionPanel.GetComponentsInChildren<ModItemButton>(true))
        {
            // Match the existing shop entries by icon so the panel works even if
            // the optional purchase/category Inspector fields were not saved.
            foreach (ShopItemDisplayData shopItem in shopItems)
            {
                if (shopItem == null || item.itemIcon == null || shopItem.itemIcon != item.itemIcon)
                    continue;
                ShopItemPurchase owner = shopItem.purchaseHandler != null
                    ? shopItem.purchaseHandler : shopItem.GetComponent<ShopItemPurchase>();
                if (owner == null) continue;
                item.purchase = owner;
                item.selectionController = this;
                string name = shopItem.itemName != null ? shopItem.itemName.ToLowerInvariant() : "";
                if (name.Contains("bait"))
                {
                    item.itemCategory = 1;
                    if (name.Contains("roach")) item.biteWaitReduction = .1f;
                    else if (name.Contains("worm")) item.biteWaitReduction = .2f;
                }
                else if (name.Contains("lure") || name.Contains("hook")) item.itemCategory = 2;
                break;
            }

            RectTransform rect = item.transform as RectTransform;
            if (rect != null && rect.parent is RectTransform)
            {
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
                rect.anchoredPosition = Vector2.zero;
            }
            item.gameObject.SetActive(item.itemCategory == category && item.purchase != null && item.purchase.IsPurchased);
        }
        modSelectionPanel.SetActive(true);
        modSelectionPanel.transform.SetAsLastSibling();
    }

    public void EquipMod(ModItemButton item)
    {
        if (item == null || item.itemCategory != activeCategory || item.purchase == null ||
            !item.purchase.IsPurchased || activeSlotIcon == null) return;
        activeSlotIcon.sprite = item.itemIcon;
        activeSlotIcon.enabled = item.itemIcon != null;
        activeSlotIcon.preserveAspect = true;
        if (activeCategory == 1 && mainSystem != null) mainSystem.EquipBait(item.biteWaitReduction);
        modSelectionPanel.SetActive(false);
    }
}
