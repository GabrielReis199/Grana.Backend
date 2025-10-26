using Grana.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Grana.Infra.EntityConfigurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.CategoryId)
            .IsRequired();

        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Value)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(p => p.PaymentMethodId)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.HasData(
            new Payment(1, 2, "Compra de supermercado", 150.75m, 1, new DateTime(2024, 01, 15)),
            new Payment(2, 3, "Pagamento de conta de luz", 89.9m, 2, new DateTime(2024, 01, 16))
        );
    }
}