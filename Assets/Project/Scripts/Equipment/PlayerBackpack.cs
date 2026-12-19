using System;
using UnityEngine;

/// <summary>
/// Хранилище надетого рюкзака как контейнер слотов.
/// Не хранит предметы сам: это «окно» на BackpackData рюкзака в слоте экипировки.
/// Рюкзак снят — хранилища нет (SlotCount = 0). Надет другой — окно показывает его данные.
/// Вешается на объект Player рядом с PlayerInventory.
/// </summary>
public class PlayerBackpack : MonoBehaviour, IItemContainer
{
    [Header("References")]
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private PlayerInventory inventory;

    private BackpackData activeData;
    private BackpackItemDefinition activeDefinition;

    /// <summary>Сменился надетый рюкзак (надели, сняли или заменили).</summary>
    public event Action ActiveBackpackChanged;

    /// <summary>Изменилось содержимое надетого рюкзака.</summary>
    public event Action ContentsChanged;

    public bool HasBackpack => activeData != null;
    public BackpackItemDefinition Definition => activeDefinition;
    public BackpackData Data => activeData;
    public int SlotCount => activeData != null ? activeData.Capacity : 0;

    private void Awake()
    {
        Resolve();
    }

    private void OnEnable()
    {
        Resolve();

        if (equipment != null)
            equipment.ContentsChanged += Reevaluate;

        // Переполнение основного инвентаря уходит в рюкзак.
        if (inventory != null)
            inventory.OverflowHandler = AddItem;

        Reevaluate();
    }

    private void OnDisable()
    {
        if (equipment != null)
            equipment.ContentsChanged -= Reevaluate;

        if (inventory != null && inventory.OverflowHandler == (Func<ItemDefinition, int, int>)AddItem)
            inventory.OverflowHandler = null;
    }

    private void Resolve()
    {
        if (equipment == null)
            equipment = GetComponent<PlayerEquipment>();

        if (equipment == null)
            equipment = FindFirstObjectByType<PlayerEquipment>();

        if (inventory == null)
            inventory = GetComponent<PlayerInventory>();

        if (inventory == null)
            inventory = FindFirstObjectByType<PlayerInventory>();

        if (equipment == null)
            Debug.LogError("[PlayerBackpack] Не найден PlayerEquipment.", this);
    }

    public InventorySlot GetSlot(int index)
    {
        return activeData != null ? activeData.GetSlot(index) : null;
    }

    /// <summary>Внутрь рюкзака нельзя класть рюкзаки (вложенность не нужна и усложняет сохранение).</summary>
    public bool CanPlace(int index, ItemDefinition item)
    {
        if (activeData == null || index < 0 || index >= activeData.Capacity)
            return false;

        return !(item is BackpackItemDefinition);
    }

    public void NotifyChanged()
    {
        ContentsChanged?.Invoke();
    }

    /// <summary>Кладёт предметы в рюкзак. Возвращает количество, которое НЕ поместилось.</summary>
    public int AddItem(ItemDefinition item, int amount)
    {
        if (activeData == null)
            return Mathf.Max(0, amount);

        return ItemTransfer.AddToContainer(this, item, amount);
    }

    /// <summary>Сколько слотов рюкзака занято.</summary>
    public int CountUsedSlots()
    {
        int used = 0;

        for (int i = 0; i < SlotCount; i++)
        {
            InventorySlot slot = GetSlot(i);

            if (slot != null && !slot.IsEmpty)
                used++;
        }

        return used;
    }

    private void Reevaluate()
    {
        BackpackData data = null;
        BackpackItemDefinition definition = null;

        InventorySlot slot = equipment != null ? equipment.GetSlot(EquipmentSlotType.Backpack) : null;

        if (slot != null && !slot.IsEmpty && slot.Item is BackpackItemDefinition backpackItem)
        {
            definition = backpackItem;
            data = slot.Data as BackpackData;

            if (data == null)
            {
                // Рюкзак без данных (например, выдан в обход инвентаря): создаём пустое хранилище.
                data = (BackpackData)backpackItem.CreateInstanceData();
                slot.SetData(data);
            }
            else
            {
                data.GrowTo(backpackItem.Capacity);
            }
        }

        if (ReferenceEquals(data, activeData))
            return;

        activeData = data;
        activeDefinition = definition;
        ActiveBackpackChanged?.Invoke();
    }
}
