[System.Serializable]
public class InventorySlot
{
    public int id;
    public ItemObject item;
    public int amount;

    public int ID => id;
    public ItemObject Item => item;
    public int Amount => amount;

    public InventorySlot(int id, ItemObject item, int amount)
    {
        this.id = id;
        this.item = item;
        this.amount = amount;
    }

    public void AddAmount(int amountAdded)
    {
        amount += amountAdded;
    }
}
