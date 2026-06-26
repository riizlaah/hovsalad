using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HovSalad.Models
{
    public class ItemIngredient
    {
        [Column("itemIngredientsID")]
        public int Id { get; set; }

        [Column("orderItemsID")]
        public int OrderItemId { get; set; }

        [Column("ingredientID")]
        public int IngredientId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; } = 1;
        public decimal TotalPrice => Quantity * Ingredient.Price;

        public virtual Ingredient Ingredient { get; set; } = null!;
        public string IngredientName => Ingredient.Name;
        public decimal IngredientPrice => Ingredient.Price;
        public string CategoryName => Ingredient.Category.Name;
        public virtual OrderItem OrderItem { get; set; } = null!;

    }
}
