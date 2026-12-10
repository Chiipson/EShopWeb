using EShopWeb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class ProducerConfiguration : IEntityTypeConfiguration<Producer>
{
    public void Configure(EntityTypeBuilder<Producer> builder)
    {
        builder.ToTable("producer");

        builder.HasKey(p=>p.Id);

        builder.Property(p=>p.Id)
            .HasColumnName("id");

        builder.Property(p=>p.Name)
            .HasColumnName("product_name")
            .IsRequired();
    }
}