using System;
using UnityEngine;

namespace RPG2D.Item
{
    public abstract class ItemObject : ScriptableObject, IComparable<ItemObject>
    {
        [SerializeField] protected string itemName;
        [SerializeField] protected int buyingPrice;
        [SerializeField] protected bool isConsumable;

        public string ItemName => itemName;
        public int BuyingPrice => buyingPrice;
        public int SellingPrice => buyingPrice / 3;
        public bool IsConsumable => isConsumable;

        public int CompareTo(ItemObject obj)
        {
            return itemName.CompareTo(obj.ItemName);
        }

        private void OnEnable()
        {
            itemName = name;
        }
    }
}