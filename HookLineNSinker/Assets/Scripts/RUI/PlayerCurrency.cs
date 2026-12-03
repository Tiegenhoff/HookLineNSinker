using UnityEngine;
using TMPro;

public class PlayerCurrency : MonoBehaviour
{
    private const string CurrencyKey = "HookLineNSinker.Player.Currency";
    public int currentCurrency = 100;
    public TMP_Text currencyText;
    public int CurrentCurrency
    {
        get { return currentCurrency; }
    }
    public event System.Action CurrencyChanged;

    private void Awake()
    {
        // A new game uses the Inspector's starting balance.
        currentCurrency = Mathf.Max(0, PlayerPrefs.GetInt(CurrencyKey, currentCurrency));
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
        SaveCurrency();
        UpdateCurrencyText();
        return true;
    }
    public void AddCurrency(int amount)
    {
        if (amount <= 0)
            return;
        currentCurrency += amount;
        SaveCurrency();
        UpdateCurrencyText();
    }
    private void SaveCurrency()
    {
        PlayerPrefs.SetInt(CurrencyKey, currentCurrency);
        PlayerPrefs.Save();
    }

    private void UpdateCurrencyText()
    {
        if (currencyText != null) currencyText.text = "$" + currentCurrency;
        CurrencyChanged?.Invoke();
    }
}