using UnityEngine;

namespace RPG2D.Item
{
    [CreateAssetMenu(fileName = "New Accessory", menuName = "Inventory System/Items/Equipment/Accessory")]
    public class AccessoryObject : EquipmentObject
    {
        private void Awake()
        {
            equipmentType = EquipmentType.Accessories;
        }
    }
}