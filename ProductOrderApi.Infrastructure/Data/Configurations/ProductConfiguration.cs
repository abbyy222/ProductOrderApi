using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductOrderApi.Domain.Entities;

namespace ProductOrderApi.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.Price)
            .IsRequired()
            .HasPrecision(18, 2); // Precision for money
        
        builder.Property(p => p.StockQuantity)
            .IsRequired();

        // Concurrency token for optimistic locking
        builder.Property(p => p.RowVersion)
             .IsConcurrencyToken()  // marks it as concurrency token
            .ValueGeneratedOnAddOrUpdate()  // Auto-generate on insert/update
            .HasDefaultValueSql("randomblob(8)");  // SQLite function to generate bytes

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .IsRequired(false);

        // Index for performance
        builder.HasIndex(p => p.Name);
    }
}