using EShopWeb.Entities;
using EShopWeb.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("cart");

        builder.HasKey(c=>c.Id);

        builder.Property(c=> c.Id)
            .HasColumnName("id");

        builder.Property(c=>c.CartStatus)
            .HasColumnName("cart_status")
            .HasConversion(
                v=>v.ToString(),
                v=> Enum.Parse<CartStatus>(v)
            )
            .IsRequired();
        
        builder.HasOne(c=>c.User)
            .WithMany(u=>u.Carts)
            .HasForeignKey(c=>c.User);
    }
}