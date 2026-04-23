namespace PC_25.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ItemIngredient
    {
        [Key]
        public int itemIngredientsID { get; set; }

        public int orderItemsID { get; set; }

        public int ingredientID { get; set; }

        public int quantity { get; set; }

        public string Category => Ingredient.Category.categoryName;
        public string Name => Ingredient.ingredientName;
        public decimal Price => Convert.ToInt32(Ingredient.price);
        public decimal Subtotal => Convert.ToInt32(Ingredient.price * quantity);

        public virtual Ingredient Ingredient { get; set; }

        public virtual OrderItem OrderItem { get; set; }

    }
}
