using UnityEngine;

namespace RPG2D.Item
{
    [CreateAssetMenu(fileName = "New Healing Item", menuName = "Inventory System/Items/Healing Item")]
    public class HealingObject : ItemObject
    {
        [SerializeField] private int healAmount;
    }
}