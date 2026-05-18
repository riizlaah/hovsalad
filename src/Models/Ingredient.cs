using System;
using System.Collections.Generic;

namespace HovSalad2.Models;

public partial class Ingredient
{
    public int IngredientId { get; set; }

    public int CategoryId { get; set; }

    public string IngredientName { get; set; } = null!;

    public decimal Price { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<ItemIngredient> ItemIngredients { get; set; } = new List<ItemIngredient>();
}
