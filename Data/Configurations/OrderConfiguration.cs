using EShopWeb.Entities;
using EShopWeb.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("order", table =>
        {
            table.HasCheckConstraint(
                "ck_order_order_price_non_negative",
                "order_price >= 0"
            );
        });

        builder.HasKey(o=>o.Id);

        builder.Property(o=>o.Id)
            .HasColumnName("id");

        builder.Property(o=>o.Price)
            .HasColumnName("order_price")
            .HasPrecision(18,2)
            .IsRequired();

        builder.Property(o=>o.PlaceOrderDate)
            .HasColumnName("order_date")
            .IsRequired();

        builder.Property(o=>o.OrderStatus)
            .HasColumnName("order_status")
            .HasConversion(
                v => v.ToString(),
                v=> Enum.Parse<OrderStatus>(v)
            )
            .IsRequired();

        builder.HasOne(o=>o.User)
            .WithMany(u=>u.Orders)
            .HasForeignKey(o=>o.UserId);
    }
}