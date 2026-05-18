using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HovSalad2.Models;

public partial class HovSaladContext : DbContext
{
    public HovSaladContext()
    {
    }

    public HovSaladContext(DbContextOptions<HovSaladContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<CustomerOrder> CustomerOrders { get; set; }

    public virtual DbSet<Ingredient> Ingredients { get; set; }

    public virtual DbSet<ItemIngredient> ItemIngredients { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\mssqllocaldb;Integrated Security=true;Database=HovSalad");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Category__23CAF1F8CBA4DE6E");

            entity.ToTable("Category");

            entity.Property(e => e.CategoryId).HasColumnName("categoryID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("categoryName");
        });

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(e => e.CustomerOrderId).HasName("PK__Customer__2F02B14F0055F133");

            entity.ToTable("CustomerOrder");

            entity.HasIndex(e => e.CustomerOrderCode, "UQ_CustomerOrderCode").IsUnique();

            entity.Property(e => e.CustomerOrderId).HasColumnName("customerOrderID");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("customerName");
            entity.Property(e => e.CustomerOrderCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("customerOrderCode");
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("orderDate");
            entity.Property(e => e.TotalPrice)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("totalPrice");
        });

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.HasKey(e => e.IngredientId).HasName("PK__Ingredie__2753A6C7D7815A77");

            entity.ToTable("Ingredient");

            entity.Property(e => e.IngredientId).HasColumnName("ingredientID");
            entity.Property(e => e.CategoryId).HasColumnName("categoryID");
            entity.Property(e => e.IngredientName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ingredientName");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("price");

            entity.HasOne(d => d.Category).WithMany(p => p.Ingredients)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ingredient_Category");
        });

        modelBuilder.Entity<ItemIngredient>(entity =>
        {
            entity.HasKey(e => e.ItemIngredientsId).HasName("PK__ItemIngr__9E0FA7BA7569B110");

            entity.HasIndex(e => new { e.OrderItemsId, e.IngredientId }, "UQ_ItemIngredient").IsUnique();

            entity.Property(e => e.ItemIngredientsId).HasColumnName("itemIngredientsID");
            entity.Property(e => e.IngredientId).HasColumnName("ingredientID");
            entity.Property(e => e.OrderItemsId).HasColumnName("orderItemsID");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.Ingredient).WithMany(p => p.ItemIngredients)
                .HasForeignKey(d => d.IngredientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ItemIngredients_Ingredient");

            entity.HasOne(d => d.OrderItems).WithMany(p => p.ItemIngredients)
                .HasForeignKey(d => d.OrderItemsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ItemIngredients_OrderItems");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemsId).HasName("PK__OrderIte__3EDA33F2A3073432");

            entity.Property(e => e.OrderItemsId).HasColumnName("orderItemsID");
            entity.Property(e => e.CustomerOrderId).HasColumnName("customerOrderID");
            entity.Property(e => e.ItemType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("itemType");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.CustomerOrder).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.CustomerOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_CustomerOrder");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
