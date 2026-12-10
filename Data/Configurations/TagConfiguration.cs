using EShopWeb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("tag");

        builder.HasKey(t=>t.Id);

        builder.Property(t=>t.Id)
            .HasColumnName("id");

        builder.Property(t=>t.Name)
            .HasColumnName("tag_name")
            .IsRequired();
    }
}