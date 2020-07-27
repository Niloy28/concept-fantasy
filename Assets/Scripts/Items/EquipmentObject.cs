using UnityEngine;

public abstract class EquipmentObject : ItemObject
{
    [SerializeField] protected EquipmentType equipmentType;
    [SerializeField] protected Stats equipmentStats;

    public EquipmentType EquipmentType => equipmentType;
}
