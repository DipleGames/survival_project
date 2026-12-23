public static class ItemRules
{
    public static EquipmentSlotType GetSlotType(ItemInfo item)
    {
        if (item == null)
            return EquipmentSlotType.None;

        string method = item.Acquisition_Method;

        if (item.Item_Type == "Weapon" && (method == "Melee" || method == "Range"))
            return EquipmentSlotType.Weapon;

        if (item.Item_Type != "Tool")
            return EquipmentSlotType.None;

        return method switch
        {
            "Mining" => EquipmentSlotType.Mining,
            "Logging" => EquipmentSlotType.Logging,
            "Farming" => EquipmentSlotType.Farming,
            "Fishing" => EquipmentSlotType.Fishing,
            _ => EquipmentSlotType.None
        };
    }

    public static bool CanEquipItem(ItemInfo item)
    {
        return GetSlotType(item) != EquipmentSlotType.None;
    }

    public static bool CanEquipItem(ItemInfo item, EquipmentSlotType slotType)
    {
        return slotType != EquipmentSlotType.None && GetSlotType(item) == slotType;
    }

    public static bool CanRegisterQuickSlot(ItemInfo item)
    {
        return item != null && !CanEquipItem(item);
    }

    public static bool CanConsume(ItemInfo item)
    {
        return CanRegisterQuickSlot(item) && item.Item_Type == "Consumable" && item.isConsumable == 1;
    }

    public static int GetSlotOrder(ItemInfo item)
    {
        return GetSlotType(item) switch
        {
            EquipmentSlotType.Weapon => 0,
            EquipmentSlotType.Mining => 1,
            EquipmentSlotType.Logging => 2,
            EquipmentSlotType.Farming => 3,
            EquipmentSlotType.Fishing => 4,
            _ => 5
        };
    }
}
