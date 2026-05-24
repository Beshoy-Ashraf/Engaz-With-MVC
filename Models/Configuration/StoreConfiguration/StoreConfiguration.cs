using ITIProject.Models.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITIProject.Models.Configuration.StoreConfiguration;

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
      public void Configure(EntityTypeBuilder<Store> builder)
      {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Code).IsRequired();
            builder.HasIndex(s => s.Code).IsUnique();
            builder.Property(s => s.Password).IsRequired();
      }
}