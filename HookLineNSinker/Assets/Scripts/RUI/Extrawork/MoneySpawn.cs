using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoneySpawn : MonoBehaviour
{
    public GameObject moneyPrefab;
    public float moveSpeed = 5f;
    public Camera cam; // Kept for existing Inspector assignments.
    [SerializeField] private int maxMoneySprites = 40;
    private int pendingFishValue;
    private bool hasPendingMoney;
    private readonly List<GameObject> activeMoney = new List<GameObject>();

    // Called when a fish is caught. The popup animation starts the effect later.
    public void SpawnMoney(int fishValue)
    {
        pendingFishValue = Mathf.Max(0, fishValue);
        hasPendingMoney = true;
    }

    // Called by the animation when the fish details popup is shown.
    public void PlayPendingMoney()
    {
        if (!hasPendingMoney) return;
        hasPendingMoney = false;
        if (moneyPrefab == null)
        {
            Debug.LogWarning("MoneySpawn needs a money prefab.", this);
            return;
        }
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("MoneySpawn needs to be inside a Canvas.", this);
            return;
        }
        canvas = canvas.rootCanvas;
        RectTransform root = canvas.transform as RectTransform;
        if (root == null) return;
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector2 startScreen = RectTransformUtility.WorldToScreenPoint(uiCamera, transform.position);
        Vector2 start;
        Vector2 end;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, startScreen, uiCamera, out start) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(root,
                new Vector2(-60f, Screen.height + 60f), uiCamera, out end)) return;

        int count = Mathf.Min(pendingFishValue / 10 + 1, Mathf.Max(1, maxMoneySprites));
        for (int i = 0; i < count; i++)
        {
            GameObject money = Instantiate(moneyPrefab, root, false);
            RectTransform rect = money.transform as RectTransform;
            if (rect == null) { Destroy(money); continue; }
            Image image = money.GetComponent<Image>();
            if (image != null) image.raycastTarget = false;
            MoneyVisibibility visibility = money.GetComponent<MoneyVisibibility>();
            if (visibility != null) visibility.enabled = false;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.localPosition = start;
            rect.SetAsLastSibling();
            activeMoney.Add(money);
            StartCoroutine(MoneyFly(money, rect, start, end));
        }
    }

    private IEnumerator MoneyFly(GameObject money, RectTransform rect, Vector2 start, Vector2 end)
    {
        Vector2 spread = start + Random.insideUnitCircle * Random.Range(35f, 100f);
        float spreadDuration = Random.Range(.15f, .3f);
        float elapsed = 0f;
        while (elapsed < spreadDuration && rect != null)
        {
            elapsed += Time.deltaTime;
            rect.localPosition = Vector2.Lerp(start, spread, Mathf.Clamp01(elapsed / spreadDuration));
            yield return null;
        }
        float duration = Mathf.Max(.15f, 4f / Mathf.Max(.1f, moveSpeed)) * Random.Range(.85f, 1.15f);
        elapsed = 0f;
        while (elapsed < duration && rect != null)
        {
            elapsed += Time.deltaTime;
            rect.localPosition = Vector2.Lerp(spread, end, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        activeMoney.Remove(money);
        if (money != null) Destroy(money);
    }

    private void OnDisable()
    {
        // The popup can be closed while the effect is playing.
        foreach (GameObject money in activeMoney)
            if (money != null) Destroy(money);
        activeMoney.Clear();
    }
}
