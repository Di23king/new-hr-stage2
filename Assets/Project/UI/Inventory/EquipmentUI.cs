using UnityEngine;

/// <summary>
/// Панель экипировки: привязывает пять слотов UI к PlayerEquipment и обновляет их.
/// Порядок слотов в массиве = EquipmentSlotType (голова, броня, рюкзак, доп. 1, доп. 2).
/// Вешается на EquipmentPanel (находится внутри InventoryPanel, активна только при открытом инвентаре).
/// </summary>
public class EquipmentUI : MonoBehaviour
{
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private InventorySlotUI[] slotUIs;

    private bool initialized;

    private void OnEnable()
    {
        if (equipment == null)
            equipment = FindFirstObjectByType<PlayerEquipment>();

        if (equipment == null || slotUIs == null)
        {
            Debug.LogError("[EquipmentUI] Не найден PlayerEquipment или не назначены слоты.", this);
            return;
        }

        if (!initialized)
        {
            for (int i = 0; i < slotUIs.Length; i++)
                if (slotUIs[i] != null)
                    slotUIs[i].Initialize(equipment, i);

            initialized = true;
        }

        equipment.ContentsChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (equipment != null)
            equipment.ContentsChanged -= Refresh;
    }

    private void Refresh()
    {
        for (int i = 0; i < slotUIs.Length; i++)
            if (slotUIs[i] != null)
                slotUIs[i].Setup(equipment.GetSlot(i));
    }
}
