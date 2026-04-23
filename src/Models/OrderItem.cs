namespace PC_25.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Linq;

    public partial class OrderItem
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public OrderItem()
        {
            ItemIngredients = new HashSet<ItemIngredient>();
        }

        [Key]
        public int orderItemsID { get; set; }

        public int customerOrderID { get; set; }

        [Required]
        [StringLength(50)]
        public string itemType { get; set; }

        public int quantity { get; set; }

        public int Price => Convert.ToInt32(ItemIngredients.Sum(ii => ii.Ingredient.price * ii.quantity));

        public virtual CustomerOrder CustomerOrder { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ItemIngredient> ItemIngredients { get; set; }
    }
}
