using System.Collections;
using ITIProject.Models.Entities.Customers;
using ITIProject.Models.Entities.Items;
using ITIProject.Models.Entities.Orders;
using ITIProject.Models.Entities.Staffs;
using ITIProject.Models.Entities.Stores;
using Microsoft.EntityFrameworkCore;

namespace ITIProject.Models.Context;

public class AppDBContext(DbContextOptions<AppDBContext> options) : DbContext(options)
{
      public DbSet<Store> Stores { get; set; }
      public DbSet<Staff> Staffs { get; set; }
      public DbSet<Item> Items { get; set; }
      public DbSet<StoreStockLevel> StoreStockLevels { get; set; }
      public DbSet<Customer> Customers { get; set; }
      public DbSet<Order> Orders { get; set; }
      public DbSet<OrderItem> OrderItems { get; set; }

      override protected void OnModelCreating(ModelBuilder modelBuilder)
      {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);
      }

}

public class StoreStockLevel
{
}