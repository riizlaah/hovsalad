using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HovSalad.Models
{
    public class CustomerOrder
    {
        [Column("customerOrderID")]
        public int Id { get; set; }

        [Column("customerOrderCode")]
        public string Code { get; set; } = "";

        [Column("customerName")]
        public string CustomerName { get; set; } = "";

        [Column("totalPrice")]
        public decimal TotalPrice { get; set; }

        [Column("orderDate")]
        public DateTime OrderDate { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
