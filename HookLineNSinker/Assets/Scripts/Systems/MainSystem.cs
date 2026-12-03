using HookLineNSinker;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Allows this script to access Unity's UI Slider component
using UnityEngine.UI;
using TMPro;

public class MainSystem : MonoBehaviour
{
    // ex
    [SerializeField] private CastingFunction castingFunction;
    [SerializeField] private FishingMinigame fishingMinigame;
    [SerializeField] private int depth = -670;
    private Coroutine playLoop;

    private const string RodTierKey = "HookLineNSinker.Player.RodTier";

    [Header("Rod progression")]
    [SerializeField] private PlayerCurrency playerCurrency;
    [SerializeField] private Button[] upgradeButtons;
    [SerializeField] private TMP_Text upgradeLabelTemplate;
    [SerializeField] private int[] rodUpgradeCosts = { 75, 150, 250, 400, 600, 850, 1200 };
    [SerializeField, Range(1, 8)] private int unlockedTier = 1;
    [Header("Rod upgrade colors")]
    [SerializeField] private Image rodUpgradeImage;
    [SerializeField] private Color[] rodTierColors =
    {
        Color.white,
        new Color(.75f, .85f, .72f),
        new Color(.55f, .8f, .95f),
        new Color(.38f, .72f, .92f),
        new Color(.68f, .48f, .9f),
        new Color(.92f, .46f, .67f),
        new Color(1f, .69f, .32f),
        new Color(1f, .88f, .38f)
    };
    private FishColorSwap rodColorSwap;
    private readonly List<TMP_Text> upgradeLabels = new List<TMP_Text>();
    public int UnlockedTier => unlockedTier;
    public float EquippedBaitWaitReduction { get; private set; }
    public event System.Action RodUpgraded;

    private void Awake()
    {
        // Resolve the active RUI (1) explicitly, including its inactive panels.
        GameObject rui = GameObject.Find("CanvasRUI (1)");
        if (rui != null)
        {
            Transform rodPanel = rui.transform.Find("RodManagement");
            Transform rodVisual = rodPanel != null ? rodPanel.Find("RodImage") : null;
            if (rodUpgradeImage == null && rodVisual != null)
                rodUpgradeImage = rodVisual.GetComponent<Image>();
            Transform rodButton = rodPanel != null ? rodPanel.Find("UpgradeRodButton") : null;
            Button button = rodButton != null ? rodButton.GetComponent<Button>() : null;
            if (button != null) upgradeButtons = new[] { button };
            if (upgradeLabelTemplate == null)
            {
                Transform currencyLabel = rui.transform.Find("SideUI/InfoPanelTop/Currency");
                if (currencyLabel != null) upgradeLabelTemplate = currencyLabel.GetComponent<TMP_Text>();
            }
        }
        if (rodUpgradeCosts == null || rodUpgradeCosts.Length < 7)
            rodUpgradeCosts = new[] { 75, 150, 250, 400, 600, 850, 1200 };
        unlockedTier = Mathf.Clamp(PlayerPrefs.GetInt(RodTierKey, unlockedTier), 1, 8);
        if (playerCurrency == null) playerCurrency = GetComponent<PlayerCurrency>();
        if (playerCurrency != null) playerCurrency.CurrencyChanged += RefreshUpgradeLabels;
        if (upgradeButtons != null)
        {
            foreach (Button button in upgradeButtons)
            {
                if (button == null) continue;
                button.onClick.AddListener(UpgradeRod);
                if (upgradeLabelTemplate == null) continue;
                TMP_Text label = Instantiate(upgradeLabelTemplate, button.transform);
                label.gameObject.name = "UpgradeCostLabel";
                label.gameObject.SetActive(true);
                label.raycastTarget = false;
                label.alignment = TextAlignmentOptions.Center;
                label.enableAutoSizing = true;
                label.fontSizeMin = 12;
                label.fontSizeMax = 28;
                RectTransform rect = label.rectTransform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = new Vector2(4, 4);
                rect.offsetMax = new Vector2(-4, -4);
                upgradeLabels.Add(label);
            }
        }
        RefreshUpgradeLabels();
        ApplyRodColor();
    }

    private void Start()
    {
        // Also refresh sliders that enabled before this component loaded its tier.
        RodUpgraded?.Invoke();
    }

    private void ApplyRodColor()
    {
        if (rodUpgradeImage == null || rodTierColors == null || rodTierColors.Length == 0) return;
        if (rodColorSwap == null)
        {
            rodColorSwap = rodUpgradeImage.GetComponent<FishColorSwap>();
            if (rodColorSwap == null) rodColorSwap = rodUpgradeImage.gameObject.AddComponent<FishColorSwap>();
        }
        rodColorSwap.SetTargetImage(rodUpgradeImage);
        rodColorSwap.ChangeColor(rodTierColors[Mathf.Clamp(unlockedTier - 1, 0, rodTierColors.Length - 1)]);
    }

    private void OnDestroy()
    {
        if (playerCurrency != null) playerCurrency.CurrencyChanged -= RefreshUpgradeLabels;
        if (upgradeButtons != null)
            foreach (Button button in upgradeButtons)
                if (button != null) button.onClick.RemoveListener(UpgradeRod);
    }

    public void EquipBait(float reduction)
    {
        EquippedBaitWaitReduction = Mathf.Clamp(reduction, 0f, .9f);
    }

    public void UpgradeRod()
    {
        if (unlockedTier >= 8 || playerCurrency == null || rodUpgradeCosts == null ||
            unlockedTier - 1 >= rodUpgradeCosts.Length) return;
        if (!playerCurrency.TrySpend(rodUpgradeCosts[unlockedTier - 1]))
        {
            foreach (TMP_Text label in upgradeLabels)
                if (label != null) label.text = "$" + rodUpgradeCosts[unlockedTier - 1];
            return;
        }
        unlockedTier++;
        PlayerPrefs.SetInt(RodTierKey, unlockedTier);
        PlayerPrefs.Save();
        RefreshUpgradeLabels();
        ApplyRodColor();
        RodUpgraded?.Invoke();
    }

    private void RefreshUpgradeLabels()
    {
        bool maxed = unlockedTier >= 8 || rodUpgradeCosts == null || unlockedTier - 1 >= rodUpgradeCosts.Length;
        int cost = maxed ? 0 : rodUpgradeCosts[unlockedTier - 1];
        foreach (TMP_Text label in upgradeLabels)
            if (label != null) label.text = maxed ? "" : "$" + cost;
        if (upgradeButtons != null)
            foreach (Button button in upgradeButtons)
                if (button != null) button.interactable = !maxed && playerCurrency != null;
    }


    public bool pause; // Will disable the ability to activate the fish mingame

    public FishingRod currentFishingRod;
    public Lure currentLure;
    public List<Bait> currentBait;

    //private HookLineNSinker.CastingFunction

    /* Lets split up the depths into parts (each will be at the tier's end point) (390 intervals)
     * Top -280
     * 1: -670
     * 2: -1060
     * 3: -1450
     * 4: -1840
     * 5: -2230
     * 6: -2620
     * 7: -3010
     * 8: -3400(End)
     * Remember some tiers can have repeat fish 
     */


    // call from the play button at the start
    public void BeginPlay()
    {
        if (playLoop != null)
            return;
        // call a load script function
        //blank

        // Begin loop
        playLoop = StartCoroutine(PlayLoop());

    }

    private IEnumerator PlayLoop()
    {
        while (true)
        {
            Debug.Log($"Starting Casting");
            castingFunction.Cast(depth);

            while (!fishingMinigame.inPlay)
            {
                yield return null;
            }

            Debug.Log($"End Casting");
            castingFunction.StopCasting();

            while (fishingMinigame.inPlay)
            {
                yield return null;
            }

            yield return null;
        }
    }

    // Updates the fishing depth using the selected depth tier
    public void SetFishingDepth(HookLineNSinker.FishingDepth selectedTier)
    {
        // Restrict casting to the tiers unlocked by the rod.
        int tier = Mathf.Clamp((int)selectedTier, 1, unlockedTier);
        depth = HookLineNSinker.FishingDepthUtility.GetDepthValue((FishingDepth)tier);

        // Restart only an active casting wait, never an already-started catch.
        if (castingFunction != null)
            castingFunction.UpdateCastingDepth(depth);

        // Prints the selected depth so it can be checked in the Console
        Debug.Log("Fishing depth changed to: " + depth);
    }

    // Returns the currently selected fishing depth
    public int GetFishingDepth()
    {
        // Returns the depth currently stored by MainSystem
        return depth;
    }

}

// Note to self: Don't forget to fix the handle rotation when slidiing
// Also fix the Skill Check position
// Also add a click to start the fishing process
