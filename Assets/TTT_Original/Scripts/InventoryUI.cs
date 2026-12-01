
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [Header("Current Treat Counts")]
    [SerializeField] private int _candyCornCount = 0;
    [SerializeField] private int _kickCatsCount = 0;
    [SerializeField] private int _lJJCupsCount = 0;
    [SerializeField] private int _bootsCount = 0;

    public int candyCornCount
    {
        get { return _candyCornCount; }
        private set { _candyCornCount = value; }
    }

    public int kickCatsCount
    {
        get { return _kickCatsCount; }
        private set { _kickCatsCount = value; }
    }

    public int lJJCupsCount
    {
        get { return _lJJCupsCount; }
        private set { _lJJCupsCount = value; }
    }

    public int bootsCount
    {
        get { return _bootsCount; }
        private set { _bootsCount = value; }
    }

    [Header("Inventory UI Section")]
    [SerializeField] private RectTransform inventoryPanel;

    public bool isInventoryVisible { get; private set; } = false;

    [SerializeField] private float inventoryAnimationDuration = 0.5f;
    [SerializeField] private Vector3 inventoryHiddenPosition = new Vector3(0, -800, 0);
    [SerializeField] private Vector3 inventoryVisiblePosition = Vector3.zero;

    [Header("Quantity Texts")]
    [SerializeField] private TMP_Text spooklesQuantityText;
    [SerializeField] private TMP_Text candyCornQuantityText;
    [SerializeField] private TMP_Text kickCatsQuantityText;
    [SerializeField] private TMP_Text lJJCupsQuantityText;
    [SerializeField] private TMP_Text bootsQuantityText;

    // ==========================================
    // RPG INVENTORY
    // ==========================================

    [Header("RPG Inventory References")]
    [SerializeField] private Inventory inventory;
    [SerializeField] private EquipmentManager equipmentManager;

    [Header("Inventory Grid")]
    [SerializeField] private Transform itemGrid;
    [SerializeField] private InventorySlotUI slotPrefab;

    [Header("Selected Item Details")]
    [SerializeField] private Image selectedItemIcon;
    [SerializeField] private TMP_Text selectedItemName;
    [SerializeField] private TMP_Text selectedItemDescription;
    [SerializeField] private TMP_Text selectedItemQuantity;

    [Header("Item Action")]
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionButtonText; 
    
    [Header("Equipment UI")]
    [SerializeField] private EquipmentSlotUI helmetSlotUI;
    [SerializeField] private EquipmentSlotUI chestSlotUI;

    private readonly List<InventorySlotUI> slotUIs = new();

    private int selectedSlotIndex = -1;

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
        isInventoryVisible = false;

        if (inventoryPanel != null)
            inventoryPanel.localPosition = inventoryHiddenPosition;

        // Find components if they weren't assigned manually.
        if (inventory == null)
            inventory = FindFirstObjectByType<Inventory>();

        if (equipmentManager == null)
            equipmentManager = FindFirstObjectByType<EquipmentManager>();

        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshInventory;
            CreateInventorySlots();
            RefreshInventory();
        }

        if (actionButton != null)
        {
            actionButton.onClick.AddListener(UseSelectedItem);
            actionButton.gameObject.SetActive(false);
        }

        if (equipmentManager != null)
        {
            helmetSlotUI.Initialize(equipmentManager, this);
            chestSlotUI.Initialize(equipmentManager, this);
        }

        ClearSelectedItem();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }
    }

    // ==========================================
    // INVENTORY TOGGLE
    // ==========================================

    public void ToggleInventory()
    {
        if (inventoryPanel == null)
            return;

        inventoryPanel.DOKill();

        if (isInventoryVisible)
        {
            inventoryPanel.DOLocalMove(
                inventoryHiddenPosition,
                inventoryAnimationDuration
            ).SetEase(Ease.InOutQuad);

            isInventoryVisible = false;
        }
        else
        {
            inventoryPanel.DOLocalMove(
                inventoryVisiblePosition,
                inventoryAnimationDuration
            ).SetEase(Ease.InOutQuad);

            isInventoryVisible = true;
        }
    }

    // ==========================================
    // INVENTORY SLOT GENERATION
    // ==========================================

    private void CreateInventorySlots()
    {
        if (itemGrid == null || slotPrefab == null)
        {
            Debug.LogError("Inventory grid or slot prefab is missing!");
            return;
        }

        foreach (Transform child in itemGrid)
        {
            Destroy(child.gameObject);
        }

        slotUIs.Clear();

        for (int i = 0; i < inventory.Capacity; i++)
        {
            InventorySlotUI slotUI = Instantiate(slotPrefab, itemGrid);

            slotUI.Initialize(i, this);

            slotUIs.Add(slotUI);
        }
    }

    // ==========================================
    // INVENTORY REFRESH
    // ==========================================

    public void RefreshInventory()
    {
        if (inventory == null)
            return;

        for (int i = 0; i < slotUIs.Count; i++)
        {
            InventorySlot slot = inventory.Slots[i];

            slotUIs[i].Refresh(
                slot,
                selectedSlotIndex == i
            );
        }

        // Clear details if selected item no longer exists.
        if (selectedSlotIndex >= 0)
        {
            InventorySlot selected = inventory.Slots[selectedSlotIndex];

            if (selected.IsEmpty)
                ClearSelectedItem();
            else
                UpdateSelectedItemDetails(selected);
        }

        RefreshEquipment();
    }

    // ==========================================
    // ITEM SELECTION
    // ==========================================

    public void SelectSlot(int index)
    {
        if (inventory == null ||
            index < 0 ||
            index >= inventory.Slots.Count)
            return;

        InventorySlot slot = inventory.Slots[index];

        if (slot.IsEmpty)
            return;

        selectedSlotIndex = index;

        RefreshInventory();
        UpdateSelectedItemDetails(slot);
    }

    private void UpdateSelectedItemDetails(InventorySlot slot)
    {
        ItemSO item = slot.itemData;

        selectedItemIcon.sprite = item.icon;
        selectedItemIcon.enabled = item.icon != null;

        selectedItemName.text = item.itemName;
        selectedItemDescription.text = item.description;

        selectedItemQuantity.text = "x" + slot.quantity;

        actionButton.gameObject.SetActive(true);

        if (item is ConsumableSO)
        {
            actionButton.interactable = true;
            actionButtonText.text = "Use";
        }
        else if (item is EquipmentSO)
        {
            actionButton.interactable = true;
            actionButtonText.text = "Equip";
        }
        else
        {
            actionButton.interactable = false;
            actionButtonText.text = "Unavailable";
        }
    }

    private void ClearSelectedItem()
    {
        selectedSlotIndex = -1;

        if (selectedItemIcon != null)
        {
            selectedItemIcon.sprite = null;
            selectedItemIcon.enabled = false;
        }

        if (selectedItemName != null)
            selectedItemName.text = "";

        if (selectedItemDescription != null)
            selectedItemDescription.text = "";

        if (selectedItemQuantity != null)
            selectedItemQuantity.text = "";

        if (actionButton != null)
            actionButton.gameObject.SetActive(false);
    }

    // ==========================================
    // ITEM ACTION
    // ==========================================

    private void UseSelectedItem()
    {
        if (inventory == null || selectedSlotIndex < 0)
            return;

        InventorySlot slot = inventory.Slots[selectedSlotIndex];

        if (slot.IsEmpty)
            return;

        if (slot.itemData is ConsumableSO)
        {
            inventory.UseItem(selectedSlotIndex);
        }
        else if (slot.itemData is EquipmentSO equipment)
        {
            if (equipmentManager != null)
                equipmentManager.Equip(equipment);
        }

        RefreshInventory();
    }

    // ==========================================
    // TREAT INFO
    // ==========================================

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

    public void UpdateCurrentQuantityTexts(
        int candyCornCount,
        int kickCatsCount,
        int lJJCupsCount,
        int bootsCount)
    {
        candyCornQuantityText.text = candyCornCount.ToString();
        kickCatsQuantityText.text = kickCatsCount.ToString();
        lJJCupsQuantityText.text = lJJCupsCount.ToString();
        bootsQuantityText.text = bootsCount.ToString();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (inventory != null)
            inventory.OnInventoryChanged -= RefreshInventory;

        if (actionButton != null)
            actionButton.onClick.RemoveListener(UseSelectedItem);
    }

    public void RefreshEquipment()
    {
        if (equipmentManager == null)
            return;

        if (helmetSlotUI != null)
            helmetSlotUI.Refresh(equipmentManager.Helmet);

        if (chestSlotUI != null)
            chestSlotUI.Refresh(equipmentManager.Chest);
    }
}
