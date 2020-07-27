using OdinSerializer;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

[CreateAssetMenu(fileName = "New Inventory", menuName = "Inventory System/Inventory/Inventory Object")]
public class InventoryObject : SerializedScriptableObject
{
    [SerializeField] private ItemDatabaseObject database;
    [SerializeField] private List<InventorySlot> container;

    private void OnEnable()
    {
        //AssignItemDatabase();
    }

    private void AssignItemDatabase()
    {
        string databasePrefix = name.Split()[0];

        database = Resources.Load(string.Format("Database/{0} Database", databasePrefix)) as ItemDatabaseObject;
    }

    public void AddItem(ItemObject item, int amount)
    {
        foreach (InventorySlot slot in container)
        {
            if (slot.Item == item)
            {
                slot.AddAmount(amount);
                return;
            }
        }

        container.Add(new InventorySlot(database.GetID[item], item, amount));
    }

    public void SaveInventory()
    {
        string inventoryData = JsonUtility.ToJson(this, prettyPrint: true);
        string savePath = string.Concat(Application.persistentDataPath, "/saves/inventory/");

        if (!Directory.Exists(savePath))
            Directory.CreateDirectory(savePath);


        BinaryFormatter binaryFormatter = new BinaryFormatter();
        FileStream fileStream = File.Create(Path.Combine(savePath, name + ".sav"));

        binaryFormatter.Serialize(fileStream, inventoryData);
        fileStream.Close();
    }

    public void LoadInventory()
    {
        string loadPath = string.Concat(Application.persistentDataPath, "/saves/inventory/", name, ".sav");

        if (File.Exists(loadPath))
        {
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            FileStream fileStream = File.OpenRead(loadPath);
            JsonUtility.FromJsonOverwrite(binaryFormatter.Deserialize(fileStream).ToString(), this);

            fileStream.Close();
        }
    }

    protected override void OnAfterDeserialize()
    {
        for (int i = 0; i < container.Count; i++)
        {
            container[i].item = database.GetItem[container[i].ID];
        }
    }
}