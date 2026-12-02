using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Button buyButton;

    private ShopUi shop;
    private ShopUi.ShopEntry entry;

    public void Initialize(ShopUi owner, ShopUi.ShopEntry shopEntry)
    {
        shop = owner;
        entry = shopEntry;

        itemIcon.sprite = entry.item.icon;
        itemNameText.text = entry.item.itemName;
        priceText.text = $"{entry.price:F2} Spookles";

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => shop.BuyItem(entry));
    }
}