using System;

/// <summary>
/// Любой набор слотов с предметами: основной инвентарь, экипировка, рюкзак.
/// Нужен, чтобы перетаскивание работало между разными наборами слотов одним кодом.
/// </summary>
public interface IItemContainer
{
    int SlotCount { get; }

    InventorySlot GetSlot(int index);

    /// <summary>Можно ли положить предмет в этот слот (item == null — всегда можно).</summary>
    bool CanPlace(int index, ItemDefinition item);

    /// <summary>Сообщает подписчикам (UI и т.п.), что содержимое изменилось.</summary>
    void NotifyChanged();

    event Action ContentsChanged;
}
