
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class InventorySlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button button;
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private GameObject selectionHighlight;

    private int slotIndex;
    private InventoryUI inventoryUI;

    public void Initialize(int index, InventoryUI owner)
    {
        slotIndex = index;
        inventoryUI = owner;

        button.onClick.AddListener(OnClick);
    }

    public void Refresh(InventorySlot slot, bool isSelected)
    {
        bool isEmpty = slot == null || slot.IsEmpty;

        button.interactable = !isEmpty;

        itemIcon.enabled = !isEmpty;

        if (!isEmpty)
        {
            itemIcon.sprite = slot.itemData.icon;

            // Only consumables display stack quantities.
            bool isStackable = slot.itemData is ConsumableSO;

            quantityText.gameObject.SetActive(isStackable);

            if (isStackable)
                quantityText.text = slot.quantity.ToString();
        }
        else
        {
            quantityText.gameObject.SetActive(false);
            itemIcon.sprite = null;
        }

        if (selectionHighlight != null)
            selectionHighlight.SetActive(isSelected);
    }

    private void OnClick()
    {
        inventoryUI.SelectSlot(slotIndex);
    }
}
