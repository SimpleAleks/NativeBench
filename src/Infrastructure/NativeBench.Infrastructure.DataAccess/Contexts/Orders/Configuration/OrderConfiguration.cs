using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NativeBench.Domain.Contexts.Orders;
using NativeBench.Domain.Contexts.Products;

namespace NativeBench.Infrastructure.DataAccess.Contexts.Orders.Configuration;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.CreatedAt)
            .HasConversion(to => DateTime.SpecifyKind(to, DateTimeKind.Utc), from => from);

        builder
            .HasMany(x => x.Products)
            .WithMany()
            .UsingEntity<OrderItem>(product =>
                    product
                        .HasOne(x => x.Product)
                        .WithMany()
                        .HasForeignKey(x => x.ProductId),
                order =>
                    order
                        .HasOne(x => x.Order)
                        .WithMany(x => x.OrderItems)
                        .HasForeignKey(x => x.OrderId)
            );
    }
}