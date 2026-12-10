using EShopWeb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("product", table =>
        {
            table.HasCheckConstraint(
                "ck_product_price_non_negative",
                "price >= 0"
            );
        });

        builder.HasKey(p=>p.Id);

        builder.Property(p=>p.Id)
            .HasColumnName("id");

        builder.Property(p=>p.Name)
            .HasColumnName("product_name")
            .IsRequired();

        builder.Property(p=>p.Price)
            .HasColumnName("price")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(p=>p.Producer)
            .WithMany(pr=>pr.Products)
            .HasForeignKey(p=>p.ProducerId);

        builder.HasOne(p=>p.Category)
            .WithMany(c=>c.Products)
            .HasForeignKey(p=>p.CategoryId);

        builder.HasMany(p=>p.Tags)
            .WithMany(t=>t.Products);
    }
}