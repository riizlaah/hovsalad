namespace PC_25.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CustomerOrder")]
    public partial class CustomerOrder
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CustomerOrder()
        {
            OrderItems = new HashSet<OrderItem>();
        }

        public int customerOrderID { get; set; }

        [Required]
        [StringLength(30)]
        public string customerOrderCode { get; set; }

        [Required]
        [StringLength(100)]
        public string customerName { get; set; }

        public decimal totalPrice { get; set; }

        public DateTime? orderDate { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
