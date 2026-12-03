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
        // Layout and item references are configured on the RUI (1) objects.
        foreach (ModItemButton item in modSelectionPanel.GetComponentsInChildren<ModItemButton>(true))
            item.gameObject.SetActive(item.itemCategory == category && item.purchase != null && item.purchase.IsPurchased);
        modSelectionPanel.SetActive(true);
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
