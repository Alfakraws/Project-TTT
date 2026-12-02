using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopUi : MonoBehaviour
{
    public static ShopUi Instance { get; private set; }

    [Header("Inventory UI Section")]
    [SerializeField] private RectTransform shopPanel;

    public bool isShopVisible { get; private set; } = false;

    [SerializeField] private float shopAnimationDuration = 0.5f;
    [SerializeField] private Vector3 shopHiddenPosition = new Vector3(0, -800, 0);
    [SerializeField] private Vector3 shopVisiblePosition = Vector3.zero;
    [System.Serializable]
    public class ShopEntry
    {
        public ItemSO item;
        [Min(0)] public float price = 10f;
        [Min(1)] public int quantity = 1;
    }

    [Header("Shop Stock")]
    [SerializeField] private List<ShopEntry> shopItems = new();

    [Header("UI References")]
    [SerializeField] private Transform itemContainer;
    [SerializeField] private ShopItemUI itemPrefab;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text messageText;

    [Header("References")]
    [SerializeField] private Inventory inventory;

    private void Start()
    {
        if (inventory == null)
            inventory = FindFirstObjectByType<Inventory>();

        BuildShop();
        RefreshBalance();

        if (messageText != null)
            messageText.text = "";

        isShopVisible = false;

        if (shopPanel != null)
            shopPanel.localPosition = shopHiddenPosition;
    }

    private void BuildShop()
    {
        if (itemContainer == null || itemPrefab == null)
        {
            Debug.LogError("ShopUI is missing its item container or prefab.");
            return;
        }

        foreach (ShopEntry entry in shopItems)
        {
            if (entry.item == null)
                continue;

            ShopItemUI newItem = Instantiate(itemPrefab, itemContainer);
            newItem.Initialize(this, entry);
        }
    }

    public void BuyItem(ShopEntry entry)
    {
        if (entry == null || entry.item == null || inventory == null)
            return;

        if (GameManager.Instance == null)
            return;

        // Try to pay first.
        if (!GameManager.Instance.TrySpendSpookles(entry.price))
        {
            ShowMessage("Not enough Spookles!");
            return;
        }

        // Attempt to add the item to inventory.
        if (!inventory.AddItem(entry.item, entry.quantity))
        {
            // Refund if the inventory cannot accept the purchase.
            GameManager.Instance.AddSpookles(entry.price);

            ShowMessage("Inventory is full!");
            return;
        }

        RefreshBalance();
        ShowMessage($"Purchased {entry.item.itemName}!");
    }

    public void RefreshBalance()
    {
        if (balanceText != null && TradingSystem.Instance != null)
        {
            balanceText.text =
                $"Spookles: {TradingSystem.Instance.Spookles:F2}";
        }
    }

    private void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;

        RefreshBalance();
    }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void ToggleShop()
    {
        if (shopPanel == null)
            return;

        shopPanel.DOKill();

        if (isShopVisible)
        {
            shopPanel.DOLocalMove(
                shopHiddenPosition,
                shopAnimationDuration
            ).SetEase(Ease.InOutQuad);

            isShopVisible = false;
        }
        else
        {
            shopPanel.DOLocalMove(
                shopVisiblePosition,
                shopAnimationDuration
            ).SetEase(Ease.InOutQuad);

            isShopVisible = true;
        }
    }
    public void CloseShop()
    {
        if (shopPanel == null)
            return;

        shopPanel.DOKill();

        if (isShopVisible)
        {
            shopPanel.DOLocalMove(
                shopHiddenPosition,
                shopAnimationDuration
            ).SetEase(Ease.InOutQuad);

            isShopVisible = false;
        }
    }
}
