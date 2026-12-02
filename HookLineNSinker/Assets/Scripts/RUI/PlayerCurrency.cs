using UnityEngine;
using TMPro;

public class PlayerCurrency : MonoBehaviour
{
    public int currentCurrency = 100;
    public TMP_Text currencyText;
    public int CurrentCurrency
    {
        get { return currentCurrency; }
    }
    private void Start()
    {
        UpdateCurrencyText();
    }
    public bool TrySpend(int amount)
    {
        if (amount < 0 || currentCurrency < amount)
            return false;
        currentCurrency -= amount;
        UpdateCurrencyText();
        return true;
    }
    public void AddCurrency(int amount)
    {
        if (amount <= 0)
            return;
        currentCurrency += amount;
        UpdateCurrencyText();
    }
    private void UpdateCurrencyText()
    {
        currencyText.text = "$" + currentCurrency;
    }
}