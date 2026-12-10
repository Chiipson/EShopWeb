using EShopWeb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_item", table =>
        {
            table.HasCheckConstraint(
                "ck_order_item_quantity_non_negative",
                "quantity >= 0"
            );

            table.HasCheckConstraint(
                "ck_order_item_unit_price_non_negative",
                "unit_price >= 0"
            );
        });

        builder.HasKey(oi=>oi.Id);

        builder.Property(oi=>oi.Id)
            .HasColumnName("id");

        builder.Property(oi=>oi.Quantity)
            .HasColumnName("quantity")
            .IsRequired();

        builder.Property(oi=>oi.UnitPrice)
            .HasColumnName("unit_price")
            .HasPrecision(18,2)
            .IsRequired();

        builder.HasOne(oi=>oi.Product)
            .WithMany(p=>p.OrderItems)
            .HasForeignKey(oi=>oi.ProductId);

        builder.HasOne(oi=>oi.Order)
            .WithMany(o=>o.OrderItems)
            .HasForeignKey(oi=>oi.OrderId);
    }
}