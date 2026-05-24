using ITIProject.Models.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITIProject.Models.Configuration.OrderConfiguration;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
      public void Configure(EntityTypeBuilder<Order> builder)
      {
            builder.HasKey(s => s.Id);

            builder.HasOne(o => o.Customer)
                  .WithMany(c => c.Orders)
                  .HasForeignKey(o => o.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.Staff)
                  .WithMany(s => s.Orders)
                  .HasForeignKey(o => o.StaffId)
                  .OnDelete(DeleteBehavior.Cascade);

      }
}