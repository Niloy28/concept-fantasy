using UnityEngine;

[CreateAssetMenu(fileName = "New Armor", menuName = "Inventory System/Items/Equipment/Armor")]
public class ArmorObject : EquipmentObject
{
    private void Awake()
    {
        equipmentType = EquipmentType.Armor;
    }
}
