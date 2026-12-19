using System;

/// <summary>
/// Данные конкретного экземпляра предмета (например, содержимое рюкзака).
/// Хранятся прямо в InventorySlot и переезжают вместе с предметом при любом перемещении.
/// Создаются через ItemDefinition.CreateInstanceData(). У обычных предметов их нет (null).
/// </summary>
[Serializable]
public abstract class ItemInstanceData
{
}
