using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace PC_25.Models
{
    public partial class HovSalad : DbContext
    {
        public HovSalad()
            : base("name=HovSalad")
        {
        }

        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<CustomerOrder> CustomerOrders { get; set; }
        public virtual DbSet<Ingredient> Ingredients { get; set; }
        public virtual DbSet<ItemIngredient> ItemIngredients { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .Property(e => e.categoryName)
                .IsUnicode(false);

            modelBuilder.Entity<Category>()
                .HasMany(e => e.Ingredients)
                .WithRequired(e => e.Category)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CustomerOrder>()
                .Property(e => e.customerOrderCode)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerOrder>()
                .Property(e => e.customerName)
                .IsUnicode(false);

            modelBuilder.Entity<CustomerOrder>()
                .Property(e => e.totalPrice)
                .HasPrecision(10, 2);

            modelBuilder.Entity<CustomerOrder>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.CustomerOrder)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Ingredient>()
                .Property(e => e.ingredientName)
                .IsUnicode(false);

            modelBuilder.Entity<Ingredient>()
                .Property(e => e.price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Ingredient>()
                .HasMany(e => e.ItemIngredients)
                .WithRequired(e => e.Ingredient)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OrderItem>()
                .Property(e => e.itemType)
                .IsUnicode(false);

            modelBuilder.Entity<OrderItem>()
                .HasMany(e => e.ItemIngredients)
                .WithRequired(e => e.OrderItem)
                .WillCascadeOnDelete(false);
        }
    }
}
