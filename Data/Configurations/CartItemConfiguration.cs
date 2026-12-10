using EShopWeb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("cart_item");

        builder.HasKey(ci=>ci.Id);

        builder.Property(ci=>ci.Id).HasColumnName("id");

        builder.Property(ci=>ci.Quantity)
            .HasColumnName("quantity")
            .IsRequired();

        builder.HasOne(ci=>ci.Product)
            .WithMany(p=>p.CartItems)
            .HasForeignKey(ci=>ci.ProductId);

        builder.HasOne(ci=>ci.Cart)
            .WithMany(c=>c.CartItems)
            .HasForeignKey(ci=>ci.CartId);
    }
}