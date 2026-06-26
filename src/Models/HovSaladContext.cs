using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HovSalad.Models
{
    public class HovSaladContext: DbContext
    {
        public DbSet<CustomerOrder> CustomerOrder { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ItemIngredient> ItemIngredients { get; set; }
        public DbSet<Ingredient> Ingredient { get; set; }
        public DbSet<Category> Category { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder opt) => opt.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb;Integrated Security=true;Database=HovSalad");

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<CustomerOrder>().HasMany(c => c.OrderItems).WithOne(o => o.CustomerOrder);
            builder.Entity<CustomerOrder>().Property(c => c.OrderDate).HasDefaultValueSql("(getdate())");
            builder.Entity<OrderItem>().HasMany(o => o.ItemIngredients).WithOne(i => i.OrderItem);
            builder.Entity<ItemIngredient>().HasOne(i => i.Ingredient);
            builder.Entity<Category>().HasMany(c => c.Ingredients).WithOne(i => i.Category);
        }
    }
}
