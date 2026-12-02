using DG.Tweening;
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
    private void Start()
    {
        isShopVisible = false;

        if (shopPanel != null)
            shopPanel.localPosition = shopHiddenPosition;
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
