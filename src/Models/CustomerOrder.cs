using System;
using System.Collections.Generic;

namespace HovSalad2.Models;

public partial class CustomerOrder
{
    public int CustomerOrderId { get; set; }

    public string CustomerOrderCode { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public decimal TotalPrice { get; set; }

    public DateTime? OrderDate { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
