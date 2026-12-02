using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public enum TreatType
{
    CandyCorn,
    KickCats,
    lJJCups,
    Boots
}

public class TradingSystem : MonoBehaviour
{
    public static TradingSystem Instance { get; private set; }

    [Header("Currency")]
    [SerializeField] private float _spookles = 0f;
    public float spookles { get { return _spookles; } set { _spookles = value; } }
    public float Spookles => spookles;
    [SerializeField] private float _startingSpookles = 100f;
    public float startingSpookles { get { return _startingSpookles; } private set { _startingSpookles = value; } }

    [Header("Player Input")]
    [SerializeField] private int buyQuantity = 1;
    [SerializeField] private TreatType selectedTreatType;
    [SerializeField] private TMP_InputField buyQuantityInputField;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button sellButton;

    [Header("Current Treat Counts")]
    [SerializeField] private int _candyCornCount = 0;
    [SerializeField] private int _kickCatsCount = 0;
    [SerializeField] private int _lJJCupsCount = 0;
    [SerializeField] private int _bootsCount = 0;
    public int candyCornCount { get { return _candyCornCount; } private set { _candyCornCount = value; } }
    public int kickCatsCount { get { return _kickCatsCount; } private set { _kickCatsCount = value; } }
    public int lJJCupsCount { get { return _lJJCupsCount; } private set { _lJJCupsCount = value; } }
    public int bootsCount { get { return _bootsCount; } private set { _bootsCount = value; } }

    [Header("Current Treat Values")]
    public float candyCornValue { get; private set; } = 1f;
    public float kickCatsValue { get; private set; } = 2f;
    public float lJJCupsValue { get; private set; } = 5f;
    public float bootsValue { get; private set; } = 3f;

    [Header("Default Treat Values")]
    [SerializeField] private float defaultCandyCornValue = 1f;
    [SerializeField] private float defaultKickCatsValue = 2f;
    [SerializeField] private float defaultlJJCupsValue = 5f;
    [SerializeField] private float defaultBootsValue = 3f;

    [Header("Market Settings")]
    public float fluctuationRate { get; [SerializeField] private set; } = 0.1f; // 10% fluctuation rate
    public float interval { get; [SerializeField] private set; } = 5f; // Time interval for fluctuation in seconds
    private float periodCountdown = 0;
    private float periodSum = 0;

    [Header("Tablet Settings")]
    [SerializeField] private RectTransform tabletPanel;
    public bool isTabletVisible { get; private set; } = false;
    [SerializeField] private float tabletAnimationDuration = 0.5f;
    [SerializeField] private Vector3 tabletHiddenPosition = new Vector3(0, -800, 0);
    [SerializeField] private Vector3 tabletVisiblePosition = new Vector3(0, 0, 0);
    [SerializeField] private Image marketTimeIndicator;
    [Header("Selection Settings")]
    [SerializeField] private RectTransform selectionPreview;
    [SerializeField] private RectTransform selectedIndicator;
    [SerializeField] private Image selectionIndicatorImage;
    [SerializeField] private RectTransform[] treatStrips;
    [SerializeField] private float moveDuration = 0.25f;
    [SerializeField] private Ease moveEase = Ease.OutCubic;
    [Header("Value Texts")]
    [SerializeField] private TMP_Text spooklesValueText;
    [SerializeField] private TMP_Text candyCornValueText;
    [SerializeField] private TMP_Text kickCatsValueText;
    [SerializeField] private TMP_Text lJJCupsValueText;
    [SerializeField] private TMP_Text bootsValueText;
    [Header("Growth Rate Texts")]
    [SerializeField] private TMP_Text candyCornGrowthRateText;
    [SerializeField] private TMP_Text kickCatsGrowthRateText;
    [SerializeField] private TMP_Text lJJCupsGrowthRateText;
    [SerializeField] private TMP_Text bootsGrowthRateText;
    [Header("Quantity Texts")]
    [SerializeField] private TMP_Text candyCornQuantityText;
    [SerializeField] private TMP_Text kickCatsQuantityText;
    [SerializeField] private TMP_Text lJJCupsQuantityText;
    [SerializeField] private TMP_Text bootsQuantityText;
    [Header("Total Value Texts")]
    [SerializeField] private TMP_Text candyCornTotalValueText;
    [SerializeField] private TMP_Text kickCatsTotalValueText;
    [SerializeField] private TMP_Text lJJCupsTotalValueText;
    [SerializeField] private TMP_Text bootsTotalValueText;
    [SerializeField] private TMP_Text operationsValueText;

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

    void Start()
    {
        buyQuantityInputField.text = 1.ToString();
        buyQuantityInputField.onEndEdit.AddListener(delegate { SetBuyQuantity(int.Parse(buyQuantityInputField.text)); });
        Debug.Log($"Buy quantity set to: {buyQuantity}");
        buyButton.onClick.AddListener(BuyTreat);
        sellButton.onClick.AddListener(SellTreat);
        isTabletVisible = false;
        tabletPanel.localPosition = tabletHiddenPosition;
        periodCountdown = 0f;
        periodSum = 1f;
        spookles = startingSpookles;
        candyCornValue = defaultCandyCornValue;
        kickCatsValue = defaultKickCatsValue;
        lJJCupsValue = defaultlJJCupsValue;
        bootsValue = defaultBootsValue;
        FluctuateTreatValue();
        UpdateCurrentValueTexts();
        UpdateCurrentQuantityTexts();
        UpdateTotalValueText();
        UpdatePercentChangeRateText();
        UpdateSpooklesText();
    }

    void Update()
    {
        if (isTabletVisible)
        {
            UpdateCurrentQuantityTexts();
            UpdateTotalValueText();
            UpdateSpooklesText();
            UpdateOperationsValueText();
            marketTimeIndicator.fillAmount = periodCountdown / interval;
        }
        periodCountdown += Time.deltaTime;
        if (periodCountdown >= interval)
        {
            periodCountdown = 0f;
            periodSum += 1f;
            FluctuateTreatValue();
            UpdatePercentChangeRateText();
            UpdateCurrentValueTexts();
        }
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            ToggleTablet();
        }
    }

    private void BuyTreat()
    {
        if (spookles >= GetTreatValue(selectedTreatType) * buyQuantity)
        {
            spookles -= GetTreatValue(selectedTreatType) * buyQuantity;
            AdjustTreatType(selectedTreatType, buyQuantity);
            UpdateTotalValueText();
            UpdateSpooklesText();
        }
    }

    private void SellTreat()
    {
        if (GetTreatCount(selectedTreatType) >= buyQuantity)
        {
            spookles += GetTreatValue(selectedTreatType) * buyQuantity;
            AdjustTreatType(selectedTreatType, -buyQuantity);
            UpdateTotalValueText();
            UpdateSpooklesText();
        }
    }

    private float GetTreatValue(TreatType type)
    {
        switch (type)
        {
            case TreatType.CandyCorn:
                return candyCornValue;
            case TreatType.KickCats:
                return kickCatsValue;
            case TreatType.lJJCups:
                return lJJCupsValue;
            case TreatType.Boots:
                return bootsValue;
            default:
                return 0f;
        }
    }

    private int GetTreatCount(TreatType type)
    {
        switch (type)
        {
            case TreatType.CandyCorn:
                return candyCornCount;
            case TreatType.KickCats:
                return kickCatsCount;
            case TreatType.lJJCups:
                return lJJCupsCount;
            case TreatType.Boots:
                return bootsCount;
            default:
                return 0;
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

    private void FluctuateTreatValue()
    {
        candyCornValue = candyCornValue * (1 + Random.Range(-fluctuationRate, fluctuationRate));
        kickCatsValue = kickCatsValue * (1 + Random.Range(-fluctuationRate, fluctuationRate));
        lJJCupsValue = lJJCupsValue * (1 + Random.Range(-fluctuationRate, fluctuationRate));
        bootsValue = bootsValue * (1 + Random.Range(-fluctuationRate, fluctuationRate));
    }

    private void ToggleTablet()
    {
        if (tabletPanel != null)
        {
            if (isTabletVisible)
            {
                tabletPanel.DOLocalMove(tabletHiddenPosition, tabletAnimationDuration).SetEase(Ease.InOutQuad);
                isTabletVisible = false;
            }
            else
            {
                tabletPanel.DOLocalMove(tabletVisiblePosition, tabletAnimationDuration).SetEase(Ease.InOutQuad);
                isTabletVisible = true;
            }
        }
    }

    private void SetBuyQuantity(int quantity)
    {
        buyQuantity = quantity;
    }

    private float GetPercentChangeRate(float initialValue, float finalValue)
    {
        if (initialValue <= 0 || finalValue <= 0 || periodSum <= 0)
        {
            Debug.LogWarning("Invalid parameters for percent change rate calculation.");
            return 0f;
        }
        return ((finalValue - initialValue) / initialValue) * 100;
    }

    private void UpdateCurrentValueTexts()
    {
        candyCornValueText.text = "$" + candyCornValue.ToString("F2");
        kickCatsValueText.text = "$" + kickCatsValue.ToString("F2");
        lJJCupsValueText.text = "$" + lJJCupsValue.ToString("F2");
        bootsValueText.text = "$" + bootsValue.ToString("F2");
    }

    public void UpdateCurrentQuantityTexts()
    {
        candyCornQuantityText.text = "x" + candyCornCount.ToString();
        kickCatsQuantityText.text = "x" + kickCatsCount.ToString();
        lJJCupsQuantityText.text = "x" + lJJCupsCount.ToString();
        bootsQuantityText.text = "x" + bootsCount.ToString();
        InventoryUI.Instance?.UpdateCurrentQuantityTexts(candyCornCount, kickCatsCount, lJJCupsCount, bootsCount);
    }

    private void UpdatePercentChangeRateText()
    {
        candyCornGrowthRateText.text = (GetPercentChangeRate(defaultCandyCornValue, candyCornValue)).ToString("F2") + "%";
        if (GetPercentChangeRate(defaultCandyCornValue, candyCornValue) > 0)
        {
            candyCornGrowthRateText.text = "+ " + candyCornGrowthRateText.text;
            candyCornGrowthRateText.color = Color.green;
        }
        else
        {
            candyCornGrowthRateText.color = Color.red;
        }

        kickCatsGrowthRateText.text = (GetPercentChangeRate(defaultKickCatsValue, kickCatsValue)).ToString("F2") + "%";
        if (GetPercentChangeRate(defaultKickCatsValue, kickCatsValue) > 0)
        {
            kickCatsGrowthRateText.text = "+ " + kickCatsGrowthRateText.text;
            kickCatsGrowthRateText.color = Color.green;
        }
        else
        {
            kickCatsGrowthRateText.color = Color.red;
        }

        lJJCupsGrowthRateText.text = (GetPercentChangeRate(defaultlJJCupsValue, lJJCupsValue)).ToString("F2") + "%";
        if (GetPercentChangeRate(defaultlJJCupsValue, lJJCupsValue) > 0)
        {
            lJJCupsGrowthRateText.text = "+ " + lJJCupsGrowthRateText.text;
            lJJCupsGrowthRateText.color = Color.green;
        }
        else
        {
            lJJCupsGrowthRateText.color = Color.red;
        }

        bootsGrowthRateText.text = (GetPercentChangeRate(defaultBootsValue, bootsValue)).ToString("F2") + "%";
        if (GetPercentChangeRate(defaultBootsValue, bootsValue) > 0)
        {
            bootsGrowthRateText.text = "+ " + bootsGrowthRateText.text;
            bootsGrowthRateText.color = Color.green;
        }
        else
        {
            bootsGrowthRateText.color = Color.red;
        }
    }

    private void UpdateTotalValueText()
    {
        candyCornTotalValueText.text = "$" + (candyCornCount * candyCornValue).ToString("F2");
        kickCatsTotalValueText.text = "$" + (kickCatsCount * kickCatsValue).ToString("F2");
        lJJCupsTotalValueText.text = "$" + (lJJCupsCount * lJJCupsValue).ToString("F2");
        bootsTotalValueText.text = "$" + (bootsCount * bootsValue).ToString("F2");
    }

    private void UpdateSpooklesText()
    {
        spooklesValueText.text = "$" + spookles.ToString("F2");
        InventoryUI.Instance?.UpdateSpooklesText(spookles);
    }

    public void OnHover(int index)
    {
        selectionIndicatorImage.DOKill();
        selectionIndicatorImage.DOFade(1f, 0.2f);

        MoveImage(selectionPreview, treatStrips[index]);
    }

    public void OnSelect(int index)
    {
        switch (index)
        {
            case 0:
                selectedTreatType = TreatType.CandyCorn;
                break;
            case 1:
                selectedTreatType = TreatType.KickCats;
                break;
            case 2:
                selectedTreatType = TreatType.lJJCups;
                break;
            case 3:
                selectedTreatType = TreatType.Boots;
                break;
        }    
        MoveImage(selectedIndicator, treatStrips[index]);
    }

    public void OnExit(int index)
    {
        selectionIndicatorImage.DOKill();
        selectionIndicatorImage.DOFade(0f, 0.2f);
    }

    private void MoveImage(RectTransform image, RectTransform target)
    {
        image.DOKill();

        image.DOMove(target.position, moveDuration)
            .SetEase(moveEase);
    }

    private void UpdateOperationsValueText()
    {
        operationsValueText.text = $"${GetTreatValue(selectedTreatType) * buyQuantity:F2}";
    }
    public void AddSpookles(float amount)
    {
        spookles += amount;
        UpdateSpooklesText();
    }
}
