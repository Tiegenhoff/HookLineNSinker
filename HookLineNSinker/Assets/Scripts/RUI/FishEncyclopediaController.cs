using System.Collections.Generic;
using HookLineNSinker;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishEncyclopediaController : MonoBehaviour
{
    public FishInfo[] fishes;

    [Header("Contents")]
    public FishEntryButton fishEntryButtonPrefab;
    public Transform fishButtonsContainer;
    public Button previousContentsPageButton;
    public Button nextContentsPageButton;
    public TMP_Text contentsPageNumberText;
    public int fishButtonsPerPage = 6;

    [Header("Screens")]
    public GameObject fishListScreen;
    public GameObject fishDetailsScreen;

    [Header("Fish Entry")]
    public Image fishImage;
    public TMP_Text fishNameText;
    public TMP_Text weightText;
    public TMP_Text descriptionText;

    [Header("Fish Page Navigation")]
    public Button previousPageButton;
    public Button nextPageButton;
    private int currentFishIndex;
    private int currentContentsPage;
    private readonly List<FishInfo> generatedEntries = new List<FishInfo>();
    private const string CaughtKeyPrefix = "HookLineNSinker.Encyclopedia.Caught.";
    private bool initialized;

    // Called only after a catch is won, while the instantiated fish still exists.
    public void RecordCaughtFish(Fishclass fish)
    {
        if (fish == null || string.IsNullOrWhiteSpace(fish.title)) return;
        PlayerPrefs.SetInt(CaughtKeyPrefix + fish.title, 1);
        PlayerPrefs.Save();
        AddFishEntry(fish);
        if (initialized && isActiveAndEnabled && fishListScreen.activeInHierarchy)
            DisplayContentsPage();
    }

    private void RestoreCaughtFish()
    {
        GameObject systemObject = GameObject.Find("MainSystem");
        CastingFunction casting = systemObject != null ? systemObject.GetComponent<CastingFunction>() : null;
        if (casting == null)
        {
            Debug.LogWarning("Encyclopedia could not find the casting system to restore caught fish.");
            return;
        }
        foreach (Fishclass fish in casting.GetConfiguredFish())
        {
            if (!string.IsNullOrWhiteSpace(fish.title) && PlayerPrefs.GetInt(CaughtKeyPrefix + fish.title, 0) == 1)
                AddFishEntry(fish);
        }
    }

    private void AddFishEntry(Fishclass fish)
    {
        if (fishes == null) fishes = new FishInfo[0];
        foreach (FishInfo existing in fishes)
            if (existing != null && existing.fishName == fish.title) return;

        FishInfo info = ScriptableObject.CreateInstance<FishInfo>();
        info.fishName = fish.title;
        Image sourceImage = fish.GetComponent<Image>();
        info.fishImage = sourceImage != null ? sourceImage.sprite : null;
        info.weightText = "Weight: " + fish.weight.ToString("0.##") + " lb";
        FishFlavor flavor = fish.GetComponent<FishFlavor>();
        info.description = flavor != null ? flavor.fishFlavor : "";
        generatedEntries.Add(info);
        System.Array.Resize(ref fishes, fishes.Length + 1);
        fishes[fishes.Length - 1] = info;
    }

    private void OnDestroy()
    {
        foreach (FishInfo info in generatedEntries)
            if (info != null) Destroy(info);
    }

    // This function controlls the number of Fishes allowed on the
    // table of contents list page
    private int FishPerContentsPage
    {get { return Mathf.Max(1, fishButtonsPerPage); }}

    // This calculates how many pages ares required for the table of contents
    private int TotalContentsPages
    {
        get
        {
            return Mathf.Max(
                1,
                Mathf.CeilToInt(
                    (float)fishes.Length / FishPerContentsPage
                )
            );
        }
    }
    // Calls start() the first time EncyclopediaPanel becomes active
    // and selects the first fish as the initial fish and makes sure the encyclopedia
    // begins on the table of contents instead of a fish data entry.
    private void Start()
    {
        if (fishes == null) fishes = new FishInfo[0];
        RestoreCaughtFish();
        initialized = true;
        currentFishIndex = 0;
        ShowContents();
    }
    // This function is responsible for displaying the list of fishes (FishButtons) on
    // the table of contents
    private void DisplayContentsPage()
    {
        // remove the buttons from the previously displayed page
        foreach (Transform child in fishButtonsContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        int firstFish = currentContentsPage * FishPerContentsPage;
        int lastFish =Mathf.Min( firstFish + FishPerContentsPage,fishes.Length);
        for (int i = firstFish; i < lastFish; i++)
        {
            if (fishes[i] == null)
                continue;
            FishEntryButton newButton = Instantiate(
                fishEntryButtonPrefab,
                fishButtonsContainer
            );
            newButton.Setup(fishes[i], i, this);
        }
        contentsPageNumberText.text = "Page " + (currentContentsPage + 1) + " of " + TotalContentsPages;
        previousContentsPageButton.interactable = currentContentsPage > 0;
        nextContentsPageButton.interactable =currentContentsPage < TotalContentsPages - 1;
    }
    // this first checks that another contents page exists and adds one to the page number
    // i.e it turns to the next page
    public void NextContentsPage()
    {
        if (currentContentsPage <TotalContentsPages - 1)
        {
            currentContentsPage++;
            DisplayContentsPage();
        }
    }
    // checks that we are not on the first table of contents page
    // then subtracts one and rebuilds the contents list
    public void PreviousContentsPage()
    {
        if (currentContentsPage > 0)
        {
            currentContentsPage--;
            DisplayContentsPage();
        }
    }

    public void OpenFish(int fishIndex)
    {
        if (fishIndex < 0 || fishIndex >= fishes.Length)
            return;
        currentFishIndex = fishIndex;
        fishListScreen.SetActive(false);
        fishDetailsScreen.SetActive(true);
        DisplayCurrentFish();
    }
    // this is the "Next" button on the fish data entry screens
    public void NextFish()
    {
        if (currentFishIndex < fishes.Length - 1)
        {
            currentFishIndex++;
            DisplayCurrentFish();
        }
    }
    // this is the previous button on the fish data entry screens
    public void PreviousFish()
    {
        if (currentFishIndex > 0)
        {
            currentFishIndex--;
            DisplayCurrentFish();
        }
    }

    public void ShowContents()
    {
        currentContentsPage = currentFishIndex / FishPerContentsPage;
        fishDetailsScreen.SetActive(false);
        fishListScreen.SetActive(true);
        DisplayContentsPage();
    }

    private void DisplayCurrentFish()
    {
        FishInfo fish = fishes[currentFishIndex];
        fishNameText.text = fish.fishName;
        fishImage.sprite = fish.fishImage;
        fishImage.preserveAspect = true;
        weightText.text = fish.weightText;
        descriptionText.text = fish.description;
        previousPageButton.interactable = currentFishIndex > 0;
        nextPageButton.interactable = currentFishIndex < fishes.Length - 1;
    }
}