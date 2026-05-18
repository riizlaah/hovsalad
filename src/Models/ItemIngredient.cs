using System;
using System.Collections.Generic;

namespace HovSalad2.Models;

public partial class ItemIngredient
{
    public int ItemIngredientsId { get; set; }

    public int OrderItemsId { get; set; }

    public int IngredientId { get; set; }

    public int Quantity { get; set; }

    public string IngredientName => Ingredient.IngredientName;
    public string CategoryName => Ingredient.Category.CategoryName;

    public string Price => $"{Ingredient.Price:Rp#,##0;(Rp#,##0);Rp0}";

    public string Subtotal => $"{GetTotalPrice():Rp#,##0;(Rp#,##0);Rp0}";

    public virtual Ingredient Ingredient { get; set; } = null!;

    public virtual OrderItem OrderItems { get; set; } = null!;

    public decimal GetTotalPrice()
    {
        return Ingredient.Price * Quantity;
    }
}
