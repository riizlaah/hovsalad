using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HovSalad.Models
{
    public class OrderItem
    {
        [Column("orderItemsID")]
        public int Id { get; set; }

        [Column("customerOrderID")]
        public int CustomerOrderId { get; set; }

        [Column("itemType")]
        public string ItemType { get; set; } = "";

        [Column("quantity")]
        public int Quantity { get; set; } = 1;

        public decimal TotalPrice => ItemIngredients.Sum(ii => ii.TotalPrice) * Quantity;

        public virtual ICollection<ItemIngredient> ItemIngredients { get; set; } = new List<ItemIngredient>();
        public virtual CustomerOrder CustomerOrder { get; set; } = null!;
    }
}
