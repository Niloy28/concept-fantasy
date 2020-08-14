using RPG2D.Item;

[System.Serializable]
public class CharacterEquips
{
    public WeaponObject weapon;
    public ArmorObject armor;
    public AccessoryObject accessory1;
    public AccessoryObject accessory2;

    public WeaponObject Weapon => weapon;
    public ArmorObject Armor => armor;
    public AccessoryObject Accessory1 => accessory1;
    public AccessoryObject Accessory2 => accessory2;
}
