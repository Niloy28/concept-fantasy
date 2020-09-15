using RPG2D.Inventory;
using RPG2D.Item;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RPG2D.UI
{
    public class EquipmentUI : MonoBehaviour
    {
        [SerializeField] private GameObject buttonPrefab;
        [SerializeField] private RectTransform contentField;

        private InventoryObject inventoryObject;

        private void DisplayInventory(out List<Button> equipButtons, out List<EquipmentObject> equipments)
        {
            equipButtons = new List<Button>();
            equipments = new List<EquipmentObject>();

            List<InventorySlot> inventorySlots = new List<InventorySlot>(inventoryObject.Container);

            foreach (var inventorySlot in inventorySlots)
            {
                EquipmentObject equipment = inventorySlot.Item as EquipmentObject;
                int amount = inventorySlot.Amount;

                if (amount != 0)
                {
                    GameObject newButton = Instantiate(buttonPrefab, contentField);
                    newButton.GetComponentInChildren<TMP_Text>().text = equipment.ItemName + "   " + amount;

                    equipButtons.Add(newButton.GetComponent<Button>());
                    equipments.Add(equipment);
                }
            }

            GridLayoutGroup gridLayoutGroup = GetComponent<GridLayoutGroup>();
            contentField.sizeDelta = new Vector2(0, ((inventorySlots.Count / 2) + 1) * gridLayoutGroup.cellSize.y);
        }

        public void SetupEquipUI(CharacterEquipmentType characterEquipmentType)
        {
            // destroy old buttons
            foreach (Transform child in contentField)
            {
                Destroy(child.gameObject);
            }

            inventoryObject = PlayerInventoryManager.Instance.MapCharacterEquipmentTypeToInventory(characterEquipmentType);

            // add an unequipping button
            AddUnequipButton(characterEquipmentType);

            DisplayInventory(out List<Button> equipButtons, out List<EquipmentObject> equipments);

            foreach (Button equipButton in equipButtons)
            {
                int index = equipButtons.IndexOf(equipButton);
                equipButton.GetComponent<EquipmentHolder>().EquipmentObject = equipments[index];
                equipButton.onClick.AddListener(() => Equip(characterEquipmentType, equipments[index]));
            }
        }

        private void AddUnequipButton(CharacterEquipmentType characterEquipmentType)
        {
            Button unequipButton = Instantiate(buttonPrefab, contentField).GetComponent<Button>();

            unequipButton.GetComponentInChildren<TMP_Text>().text = "Unequip";
            unequipButton.onClick.AddListener(() => UnEquip(characterEquipmentType));

            var buttonRef = MenuManager.Instance.Menus[MenuType.EquipmentSelectionMenu].GetComponent<FirstSelectedButton>();
            if (buttonRef != null)
            {
                buttonRef.Button = unequipButton;
            }
        }

        private void Equip(CharacterEquipmentType characterEquipmentType, EquipmentObject equipment)
        {
            Character currentCharacter = UIManager.Instance.CurrentCharacter;
            var currentCharacterEquips = currentCharacter.Equips;

            if (!currentCharacterEquips.ContainsKey(characterEquipmentType) || currentCharacterEquips[characterEquipmentType] != equipment)
            {
                if (currentCharacterEquips.ContainsKey(characterEquipmentType))
                {
                    EquipmentObject oldEquip = currentCharacterEquips[characterEquipmentType];

                    currentCharacterEquips[characterEquipmentType] = null;
                    if (oldEquip != null)
                    {
                        currentCharacter.UpdateCharacterStats(oldEquip, increaseStat: false);
                        inventoryObject.AddItem(oldEquip, 1);
                    }
                }
                currentCharacterEquips[characterEquipmentType] = equipment;

                inventoryObject.RemoveItem(equipment, 1);
                currentCharacter.UpdateCharacterStats(equipment);
                UIEvent.FireStatsChangedEvent();
                UIEvent.FireEquipChangedEvent();
                MenuManager.Instance.GoBackToPrevMenu();
            }
        }

        private void UnEquip(CharacterEquipmentType characterEquipmentType)
        {
            Character currentCharacter = UIManager.Instance.CurrentCharacter;
            var currentCharacterEquips = currentCharacter.Equips;

            if (currentCharacterEquips.ContainsKey(characterEquipmentType) && currentCharacterEquips[characterEquipmentType] != null)
            {
                EquipmentObject oldEquip = currentCharacterEquips[characterEquipmentType];

                currentCharacterEquips[characterEquipmentType] = null;
                currentCharacter.UpdateCharacterStats(oldEquip, increaseStat: false);

                inventoryObject.AddItem(oldEquip, 1);
                UIEvent.FireStatsChangedEvent();
                UIEvent.FireEquipChangedEvent();
                MenuManager.Instance.GoBackToPrevMenu();
            }
        }
    }
}