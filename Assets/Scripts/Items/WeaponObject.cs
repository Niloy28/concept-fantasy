using UnityEngine;

namespace RPG2D.Item
{
    [CreateAssetMenu(fileName = "New Weapon", menuName = "Inventory System/Items/Equipment/Weapon")]
    public class WeaponObject : EquipmentObject
    {
        private void Awake()
        {
            equipmentType = EquipmentType.Weapon;
        }
    }
}