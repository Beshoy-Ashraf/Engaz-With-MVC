using ITIProject.Models.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITIProject.Models.Configuration.StoreConfiguration;

public class StoreStockStockConfiguration : IEntityTypeConfiguration<StoreStock>
{
      public void Configure(EntityTypeBuilder<StoreStock> builder)
      {
            builder.HasKey(s => s.Id);
            builder.HasOne(s => s.Store)
                  .WithMany()
                  .HasForeignKey(s => s.StoreId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Item)
                  .WithMany()
                  .HasForeignKey(s => s.ItemId)
                  .OnDelete(DeleteBehavior.Cascade);
      }
}