using System;
using System.Collections.Generic;

namespace HovSalad2.Models;

public partial class OrderItem
{
    public int OrderItemsId { get; set; }

    public int CustomerOrderId { get; set; }

    public string ItemType { get; set; } = null!;

    public int Quantity { get; set; }

    public string PriceStr => $"{GetTotalPrice():Rp#,##0;(Rp#,##0);Rp0}";
    public decimal GetTotalPrice()
    {
        return ItemIngredients.Sum(ii => ii.GetTotalPrice()) * Quantity;
    }

    public virtual CustomerOrder CustomerOrder { get; set; } = null!;

    public virtual ICollection<ItemIngredient> ItemIngredients { get; set; } = new List<ItemIngredient>();

    public void AddIngredient(Ingredient ingredient, int quantity)
    {
        var item = ItemIngredients.FirstOrDefault(ii => ii.IngredientId == ingredient.IngredientId);
        if(item != null)
        {
            item.Quantity += quantity;
        } else
        {
            ItemIngredients.Add(new ItemIngredient
            {
                IngredientId = ingredient.IngredientId,
                Ingredient = ingredient,
                Quantity = quantity
            });
        }
    }
}
