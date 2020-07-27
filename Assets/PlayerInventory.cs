using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private InventoryObject weaponInventory;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            weaponInventory.SaveInventory();
        }
        else if (Input.GetKeyDown(KeyCode.L))
        {
            weaponInventory.LoadInventory();
        }
    }
}
