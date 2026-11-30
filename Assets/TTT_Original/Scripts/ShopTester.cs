using UnityEngine;

public class ShopTester : MonoBehaviour
{
    public ItemSO healthPotion;
    public EquipmentSO helmet1;
    public EquipmentSO helmet2;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Inventory.Instance.AddItem(healthPotion, 10);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Inventory.Instance.AddItem(healthPotion, 995);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Inventory.Instance.UseItem(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            EquipmentManager.Instance.Equip(helmet1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            EquipmentManager.Instance.Equip(helmet2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            EquipmentManager.Instance.Unequip(EquipSlot.Helmet);
        }
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            Inventory.Instance.AddItem(healthPotion, 999);
        }
    }
}
