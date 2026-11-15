namespace Adapters.Out.Db.Configurations; 

using Core.Domain.Category;
using Core.Domain.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.MinimumStock).IsRequired().HasDefaultValue(0);

        // Concurrency token: UPDATE only succeeds if CurrentStock still holds the value that was read.
        // Two simultaneous movements on the same product -> the second gets DbUpdateConcurrencyException (409).
        builder.Property(p => p.CurrentStock).IsRequired().HasDefaultValue(0).IsConcurrencyToken();
        builder.Property(p => p.Barcode).IsRequired().HasMaxLength(13);
        builder.Property(p => p.IsActive).IsRequired();
        builder.HasIndex(p => p.Barcode).IsUnique();

        builder.Property(p => p.Price)
            .HasPrecision(10, 2);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Products_MinimumStock", "MinimumStock >= 0");
            t.HasCheckConstraint("CK_Products_CurrentStock", "CurrentStock >= 0");
            t.HasCheckConstraint("CK_Products_Price", "Price >= 0");
        });

        builder.HasOne<Category>()          
            .WithMany()                     
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}