using UnityEngine;

namespace RPG2D.Inventory
{
    public class PlayerInventoryManager : MonoBehaviour
    {
        [SerializeField] private InventoryObject weaponInventory;
        [SerializeField] private InventoryObject armorInventory;
        [SerializeField] private InventoryObject accessoryInventory;
        [SerializeField] private InventoryObject healingItemInventory;

        public static PlayerInventoryManager Instance { get; private set; }

        private void Awake()
        {
            ImplementSingleton();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.S))
            {
                SaveInventory();
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.L))
            {
                LoadInventory();
            }
        }

        public void SaveInventory()
        {
            weaponInventory.Save();
            armorInventory.Save();
            accessoryInventory.Save();
            healingItemInventory.Save();
        }

        public void LoadInventory()
        {
            weaponInventory.Load();
            armorInventory.Load();
            accessoryInventory.Load();
            healingItemInventory.Load();
        }
    }
}