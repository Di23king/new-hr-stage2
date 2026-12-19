using UnityEngine;

/// <summary>Обычное снаряжение: головной убор, броня, дополнительное снаряжение (фонарь, баллон и т.п.).</summary>
[CreateAssetMenu(fileName = "NewGear", menuName = "NEW HORIZON/Items/Gear (Head, Armor, Extra)", order = 2)]
public class GearItemDefinition : EquippableItemDefinition
{
    [Header("Equipment")]
    [Tooltip("Head — слот головы, Armor — броня, Extra — любой из двух дополнительных слотов.")]
    [SerializeField] private EquipmentCategory category = EquipmentCategory.Extra;

    public override EquipmentCategory Category =>
        category == EquipmentCategory.Backpack ? EquipmentCategory.Extra : category;

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();

        // Рюкзаки делаются отдельным типом предмета (BackpackItemDefinition).
        if (category == EquipmentCategory.Backpack)
            category = EquipmentCategory.Extra;
    }
#endif
}
