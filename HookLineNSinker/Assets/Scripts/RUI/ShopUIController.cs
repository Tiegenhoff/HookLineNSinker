using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUIController : MonoBehaviour
{
    [Header("Shop Items")]
    public ShopItemDisplayData[] items;

    [Header("Selected Item Display")]
    public Image selectedItemImage;
    public TMP_Text selectedItemName;
    public TMP_Text selectedItemRarity;
    public TMP_Text selectedItemDescription;
    public TMP_Text selectedItemPrice;

    [Header("Cart Action")]
    public Button cartActionButton;
    public TMP_Text cartActionButtonText;

    [Header("Cart Display")]
    public TMP_Text cartItemCountText;
    public TMP_Text cartTotalText;
    public Button checkoutButton;
    private ShopItemDisplayData selectedItem;

    private readonly List<ShopItemDisplayData> cart = new List<ShopItemDisplayData>();

    [Header("Checkout Confirmation")]
    public GameObject checkoutConfirmation;
    public TMP_Text confirmationText;
    public Button confirmPurchaseButton;
    public Button cancelPurchaseButton;
    [Header("Currency")]
    public PlayerCurrency playerCurrency;
    [Header("Shop Message")]
    public GameObject shopMessagePopup;
    public TMP_Text messageText;
    public Button messageOkayButton;
    private void Start()
    {
        foreach (ShopItemDisplayData item in items)
        {
            if (item == null)
                continue;

            ShopItemDisplayData itemForButton = item;
            Button itemButton = item.GetComponent<Button>();

            if (itemButton != null)
                itemButton.onClick.AddListener(() => SelectItem(itemForButton));
        }
        cartActionButton.onClick.AddListener(ToggleSelectedItemInCart);
        checkoutButton.onClick.AddListener(OpenCheckoutConfirmation);
        confirmPurchaseButton.onClick.AddListener(ConfirmPurchase);
        cancelPurchaseButton.onClick.AddListener(CloseCheckoutConfirmation);
        messageOkayButton.onClick.AddListener(CloseShopMessage);
        checkoutConfirmation.SetActive(false);
        shopMessagePopup.SetActive(false);
        ClearSelectedItem();
        UpdateCartDisplay();
    }

    private void SelectItem(ShopItemDisplayData item)
    {
        selectedItem = item;
        selectedItemImage.sprite = item.itemIcon;
        selectedItemImage.enabled = item.itemIcon != null;
        selectedItemImage.preserveAspect = true;
        selectedItemName.text = item.itemName;
        selectedItemRarity.text = item.rarity;
        selectedItemDescription.text = item.description;
        selectedItemPrice.text = "Price: $" + item.price;
        UpdateCartActionButton();
    }

    private void ToggleSelectedItemInCart()
    {
        if (selectedItem == null)
            return;
        if (selectedItem.purchaseHandler.IsPurchased)
            return;

        if (cart.Contains(selectedItem))

            cart.Remove(selectedItem);

        else

            cart.Add(selectedItem);

        UpdateCartActionButton();
        UpdateCartDisplay();
    }
    private void UpdateCartActionButton()
    {
        if (selectedItem == null)
        {
            cartActionButton.interactable = false;
            cartActionButtonText.text = "ADD TO CART";
            return;
        }
        if (selectedItem.purchaseHandler.IsPurchased)
        {
            cartActionButton.interactable = false;
            cartActionButtonText.text = "OWNED";
        }
        else if (cart.Contains(selectedItem))
        {
            cartActionButton.interactable = true;
            cartActionButtonText.text = "REMOVE FROM CART";
        }
        else
        {
            cartActionButton.interactable = true;
            cartActionButtonText.text = "ADD TO CART";
        }
    }
    private void UpdateCartDisplay()
    {
        int total = 0;
        foreach (ShopItemDisplayData item in cart)

            total += item.price;

        cartItemCountText.text = "Cart: " + cart.Count + " items";
        cartTotalText.text = "Total: $" + total;
        checkoutButton.interactable = cart.Count > 0;
    }
    private void ClearSelectedItem()
    {
        selectedItem = null;
        selectedItemImage.sprite = null;
        selectedItemImage.enabled = false;
        selectedItemName.text = "Select an item";
        selectedItemRarity.text = "";
        selectedItemDescription.text = "Tap an item below to view its details.";
        selectedItemPrice.text = "Price: —";
        UpdateCartActionButton();
    }
    private int CalculateCartTotal()
    {
        int total = 0;
        foreach (ShopItemDisplayData item in cart)

            total += item.price;

        return total;
    }
    private void OpenCheckoutConfirmation()
    {
        if (cart.Count == 0)
            return;
        int total = CalculateCartTotal();
        confirmationText.text = "Purchase " + cart.Count + " items for $" + total + "?";
        checkoutConfirmation.SetActive(true);
    }
    private void CloseCheckoutConfirmation()
    {
        checkoutConfirmation.SetActive(false);
    }
    private void ConfirmPurchase()
    {
        int total = CalculateCartTotal();
        if (!playerCurrency.TrySpend(total))
        {
            checkoutConfirmation.SetActive(false);
            messageText.text = "Not enough money.";
            shopMessagePopup.SetActive(true);
            return;
        }
        foreach (ShopItemDisplayData item in cart)
            item.purchaseHandler.BuyItem();
        cart.Clear();
        checkoutConfirmation.SetActive(false);
        UpdateCartDisplay();
        UpdateCartActionButton();
    }
    private void CloseShopMessage()
    {
        shopMessagePopup.SetActive(false);
    }
}