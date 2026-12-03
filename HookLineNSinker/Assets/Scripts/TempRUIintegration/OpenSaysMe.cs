using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OpenSaysMe : MonoBehaviour
{
    GameObject fish;
    Fishclass fishDetails;
    FishFlavor flavor;

    [Header("FishPopupUI")]
    public GameObject fishAnimPopup;
    public TextMeshProUGUI fishNameTEXT;
    public TextMeshProUGUI fishWeightTEXT;
    public TextMeshProUGUI fishFlavorTEXT;
    public Image fishImage;
    [Tooltip("Optional color controller for a separate image on the catch popup.")]
    public FishColorSwap rarityColor;

    public MoneySpawn mSpawn;

    public void OpenMe(GameObject fishGet)
    {
        fish = fishGet;
        fishDetails = fish.GetComponent<Fishclass>();
        flavor = fish.GetComponent<FishFlavor>();

        fishImage.sprite = fish.GetComponent<Image>().sprite;
        
        fishNameTEXT.text = fishDetails.title;
        fishWeightTEXT.text = "Weight : " + fishDetails.weight.ToString() + " lb";

        fishFlavorTEXT.text = flavor != null ? flavor.fishFlavor : "";

        if (rarityColor != null)
            rarityColor.SetFishRarity(fishDetails);
        
        if (mSpawn != null)
            mSpawn.SpawnMoney(fishDetails.getmoney());
        else
            Debug.LogWarning("OpenSaysMe has no MoneySpawn assigned.");

        fishAnimPopup.SetActive(true);
    }
}
