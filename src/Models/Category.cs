using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HovSalad.Models
{
    //[Table("Cate")]
    public class Category
    {
        [Column("categoryID")]
        public int Id { get; set; }
        [Column("categoryName")]
        public string Name { get; set; } = "";

        public virtual ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
    }
}
