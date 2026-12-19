using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    [SerializeField] private ItemDefinition item;
    [SerializeField] private int quantity;
    [SerializeReference] private ItemInstanceData data;

    public ItemDefinition Item => item;
    public int Quantity => quantity;
    public bool IsEmpty => item == null || quantity <= 0;

    /// <summary>Данные конкретного экземпляра (например, содержимое рюкзака) или null.</summary>
    public ItemInstanceData Data => data;

    internal void Set(ItemDefinition newItem, int newQuantity)
    {
        // Данные экземпляра сохраняются, пока в слоте тот же предмет (уменьшение/увеличение стопки).
        // Другой предмет получает свежие данные (null для обычных предметов).
        if (item != newItem)
            data = newItem != null ? newItem.CreateInstanceData() : null;

        item = newItem;
        quantity = newQuantity;
    }

    /// <summary>Полная замена содержимого слота вместе с данными экземпляра (обмен, перенос).</summary>
    internal void Assign(ItemDefinition newItem, int newQuantity, ItemInstanceData newData)
    {
        item = newItem;
        quantity = newQuantity;
        data = newData;
    }

    internal void SetData(ItemInstanceData newData)
    {
        data = newData;
    }

    internal void Clear()
    {
        item = null;
        quantity = 0;
        data = null;
    }
}