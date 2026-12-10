using EShopWeb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("category");

        builder.HasKey(c=>c.Id);

        builder.Property(c=>c.Id)
            .HasColumnName("id");

        builder.Property(c=>c.Name)
            .HasColumnName("category_name")
            .IsRequired();
    }
}