using RPG2D.Inventory;
using RPG2D.UI;
using UnityEngine;

public class EquipmentButton : MonoBehaviour
{
    [SerializeField] private InventoryObject inventoryObject;
    //[SerializeField] private InventoryDisplayUI inventoryDisplayUI;

    public void OpenEquipmentMenu()
    {
        var inventoryDisplayUI = UIManager.Instance.equipmentSelectionMenu.transform.GetComponentInChildren<InventoryDisplayUI>();

        inventoryDisplayUI.InventoryObject = inventoryObject;
        inventoryDisplayUI.DisplayInventory();
        MenuManager.Instance.OpenEquipmentSelectionMenu();
    }
}