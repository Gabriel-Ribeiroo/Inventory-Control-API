namespace Adapters.Out.Db.Configurations;

using Core.Domain.Product;
using Core.Domain.Transaction;
using Core.Domain.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.ProductId).IsRequired();
        builder.Property(t => t.UserId).IsRequired();
        builder.Property(t => t.Type).IsRequired().HasConversion<string>().HasMaxLength(10);
        builder.Property(t => t.Description).HasMaxLength(200);
        builder.Property(t => t.Quantity).IsRequired();
        builder.Property(t => t.CreatedAt).IsRequired();

        builder.ToTable("Transactions", t =>
        {
            t.HasCheckConstraint("CK_Transactions_Quantity", "Quantity > 0");
            t.HasCheckConstraint("CK_Transactions_Type", "Type IN ('Input', 'Output')");
        });

        builder.HasOne<Product>()                  
            .WithMany()                            
            .HasForeignKey(t => t.ProductId)       
            .OnDelete(DeleteBehavior.Restrict);   

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}
