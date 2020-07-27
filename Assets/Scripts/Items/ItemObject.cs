using UnityEngine;

public abstract class ItemObject : ScriptableObject
{
    [SerializeField] protected string itemName;
    [SerializeField] private GameObject prefab;
    [SerializeField] protected int buyingPrice;
    [SerializeField] protected bool isConsumable;

    public string ItemName => itemName;
    public int BuyingPrice => buyingPrice;
    public int SellingPrice => buyingPrice / 3;
    public bool ItemIsConsumable => isConsumable;

    private void OnEnable()
    {
        itemName = this.name;
    }
}
