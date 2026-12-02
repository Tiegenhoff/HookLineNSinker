using UnityEngine;

public class ShopItemDisplayData : MonoBehaviour
{
    public string itemName;
    public Sprite itemIcon;
    public string rarity;

    [TextArea(3, 6)]
    public string description;
    public int price;
    public ShopItemPurchase purchaseHandler;
    private void Reset()
    {
        purchaseHandler = GetComponent<ShopItemPurchase>();
    }
}