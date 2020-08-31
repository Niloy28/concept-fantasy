using RPG2D.Item;
using RPG2D.Inventory;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG2D.UI
{
    public class InventoryDisplayUI : MonoBehaviour
    {
        [SerializeField] private GameObject buttonPrefab;
        [SerializeField] private RectTransform contentField;

        private List<InventorySlot> inventorySlots;

        public InventoryObject InventoryObject { get; set; }

        public void DisplayInventory()
        {
            foreach (Transform child in contentField)
            {
                Destroy(child.gameObject);
            }

            inventorySlots = new List<InventorySlot>(InventoryObject.Container);

            foreach (var inventorySlot in inventorySlots)
            {
                ItemObject item = inventorySlot.Item;
                int amount = inventorySlot.Amount;

                GameObject newButton = Instantiate(buttonPrefab, contentField);
                newButton.GetComponentInChildren<TMP_Text>().text = item.ItemName + "   " + amount;

                string inventoryObjectType = InventoryObject.name.Split()[0].ToLower();

                switch (inventoryObjectType)
                {
                    case "weapon":
                        newButton.GetComponent<Button>().onClick.AddListener(() => UIManager.Instance.CurrentCharacter.CharacterEquips.weapon = item as WeaponObject);
                        break;
                    case "armor":
                        newButton.GetComponent<Button>().onClick.AddListener(() => UIManager.Instance.CurrentCharacter.CharacterEquips.armor = item as ArmorObject);
                        break;
                    case "accessory":
                        newButton.GetComponent<Button>().onClick.AddListener(() => UIManager.Instance.CurrentCharacter.CharacterEquips.accessory1 = item as AccessoryObject);
                        break;
                }
            }

            GridLayoutGroup gridLayoutGroup = GetComponent<GridLayoutGroup>();
            contentField.sizeDelta = new Vector2(0, inventorySlots.Count * gridLayoutGroup.cellSize.y / 2);
        }
    }
}