/// <summary>Слоты экипировки игрока. Порядок = индекс слота в PlayerEquipment и в EquipmentUI.</summary>
public enum EquipmentSlotType
{
    Head = 0,
    Armor = 1,
    Backpack = 2,
    Extra1 = 3,
    Extra2 = 4
}

/// <summary>В какие слоты можно надеть предмет.</summary>
public enum EquipmentCategory
{
    Head = 0,
    Armor = 1,
    Backpack = 2,
    /// <summary>Дополнительное снаряжение: подходит в оба дополнительных слота.</summary>
    Extra = 3
}

public static class EquipmentRules
{
    public const int SlotCount = 5;

    public static EquipmentCategory RequiredCategory(EquipmentSlotType slot)
    {
        switch (slot)
        {
            case EquipmentSlotType.Head: return EquipmentCategory.Head;
            case EquipmentSlotType.Armor: return EquipmentCategory.Armor;
            case EquipmentSlotType.Backpack: return EquipmentCategory.Backpack;
            default: return EquipmentCategory.Extra;
        }
    }
}
