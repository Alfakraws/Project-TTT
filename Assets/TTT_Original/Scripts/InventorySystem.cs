using DG.Tweening;
using TMPro;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; private set; }

    [Header("Current Treat Counts")]
    [SerializeField] private int _candyCornCount = 0;
    [SerializeField] private int _kickCatsCount = 0;
    [SerializeField] private int _lJJCupsCount = 0;
    [SerializeField] private int _bootsCount = 0;
    public int candyCornCount { get { return _candyCornCount; } private set { _candyCornCount = value; } }
    public int kickCatsCount { get { return _kickCatsCount; } private set { _kickCatsCount = value; } }
    public int lJJCupsCount { get { return _lJJCupsCount; } private set { _lJJCupsCount = value; } }
    public int bootsCount { get { return _bootsCount; } private set { _bootsCount = value; } }

    [Header("Inventory UI Section")]
    [SerializeField] private RectTransform inventoryPanel;
    public bool isInventoryVisible { get; private set; } = false;
    [SerializeField] private float inventoryAnimationDuration = 0.5f;
    [SerializeField] private Vector3 inventoryHiddenPosition = new Vector3(0, -800, 0);
    [SerializeField] private Vector3 inventoryVisiblePosition = new Vector3(0, 0, 0);

    [Header("Quantity Texts")]
    [SerializeField] private TMP_Text spooklesQuantityText;
    [SerializeField] private TMP_Text candyCornQuantityText;
    [SerializeField] private TMP_Text kickCatsQuantityText;
    [SerializeField] private TMP_Text lJJCupsQuantityText;
    [SerializeField] private TMP_Text bootsQuantityText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        isInventoryVisible = false;
        inventoryPanel.localPosition = inventoryHiddenPosition;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }
    }

    private void ToggleInventory()
    {
        if (inventoryPanel != null)
        {
            if (isInventoryVisible)
            {
                inventoryPanel.DOLocalMove(inventoryHiddenPosition, inventoryAnimationDuration).SetEase(Ease.InOutQuad);
                isInventoryVisible = false;
            }
            else
            {
                inventoryPanel.DOLocalMove(inventoryVisiblePosition, inventoryAnimationDuration).SetEase(Ease.InOutQuad);
                isInventoryVisible = true;
            }
        }
    }

    public void AdjustTreatType(TreatType type, int quantity)
    {
        switch (type)
        {
            case TreatType.CandyCorn:
                candyCornCount += quantity;
                break;
            case TreatType.KickCats:
                kickCatsCount += quantity;
                break;
            case TreatType.lJJCups:
                lJJCupsCount += quantity;
                break;
            case TreatType.Boots:
                bootsCount += quantity;
                break;
        }
    }

    public void UpdateSpooklesText(float spookles)
    {
        spooklesQuantityText.text = "$" + spookles.ToString("F2");
    }

    public void UpdateCurrentQuantityTexts(int candyCornCount, int kickCatsCount, int lJJCupsCount, int bootsCount)
    {
        candyCornQuantityText.text = candyCornCount.ToString();
        kickCatsQuantityText.text = kickCatsCount.ToString();
        lJJCupsQuantityText.text = lJJCupsCount.ToString();
        bootsQuantityText.text = bootsCount.ToString();
    }
}

