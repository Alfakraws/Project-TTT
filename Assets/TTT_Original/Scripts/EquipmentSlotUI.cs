using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentSlotUI : MonoBehaviour
{
    [Header("Slot Settings")]
    [SerializeField] private EquipSlot slotType;

    [Header("UI References")]
    [SerializeField] private Button button;
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemName;

    private EquipmentManager equipmentManager;
    private InventoryUI inventoryUI;

    public void Initialize(
        EquipmentManager manager,
        InventoryUI owner)
    {
        equipmentManager = manager;
        inventoryUI = owner;

        button.onClick.RemoveListener(OnClick);
        button.onClick.AddListener(OnClick);
    }

    public void Refresh(EquipmentSO equipment)
    {
        bool isEmpty = equipment == null;

        button.interactable = !isEmpty;
        itemIcon.enabled = !isEmpty;

        if (isEmpty)
        {
            itemIcon.sprite = null;
            itemName.text = "Empty";
        }
        else
        {
            itemIcon.sprite = equipment.icon;
            itemName.text = equipment.itemName;
        }
    }

    private void OnClick()
    {
        if (equipmentManager == null)
            return;

        if (equipmentManager.Unequip(slotType))
        {
            inventoryUI.RefreshInventory();
        }
    }
}
