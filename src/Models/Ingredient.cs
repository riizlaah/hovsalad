using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HovSalad.Models
{
    public class Ingredient
    {
        [Column("ingredientID")]
        public int Id { get; set; }

        [Column("categoryID")]
        public int CategoryId { get; set; }

        [Column("ingredientName")]
        public string Name { get; set; } = "";

        [Column("price")]
        public decimal Price { get; set; }

        public virtual Category Category { get; set; } = null!;
        public string CategoryName => Category.Name;

    }
}
