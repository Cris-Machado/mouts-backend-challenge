using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mapping;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.ToTable("SaleItems");

        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(item => item.SaleId).IsRequired();
        builder.Property(item => item.ProductId).IsRequired();
        builder.Property(item => item.ProductName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(item => item.Quantity).IsRequired();
        builder.Property(item => item.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);
        builder.Property(item => item.Discount)
            .IsRequired()
            .HasPrecision(18, 2);
        builder.Property(item => item.TotalAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(item => item.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne(item => item.Sale)
            .WithMany(sale => sale.Items)
            .HasForeignKey(item => item.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
