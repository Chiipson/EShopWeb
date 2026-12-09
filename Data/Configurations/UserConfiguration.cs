using EShopWeb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", table=>
        {
            table.HasCheckConstraint(
                "CK_Users_DateOfBirth",
                "\"DateOfBirth\" IS NULL OR \"DateOfBirth\" <= CURRENT_DATE"
            );
        });

        builder.HasKey(u=>u.Id);

        builder.Property(u=>u.Id).HasColumnName("Id");

        builder.Property(u=>u.Email)
            .HasColumnName("EmailAdress")
            .HasMaxLength(254)
            .IsRequired();
        
        builder.Property(u=>u.PasswordHash)
            .HasColumnName("HashedPassword")
            .HasColumnType("text")
            .IsRequired();

        builder.OwnsOne(u=>u.UserInfo, info=>
        {
            info.Property(i=>i.Name)
                .HasColumnName("Username")
                .HasMaxLength(30)
                .IsRequired();

            info.Property(i=>i.Surname)
                .HasColumnName("UserSurname")
                .HasMaxLength(40)
                .IsRequired();

            info.Property(i=>i.TelephoneNumber)
                .HasColumnName("Telephone")
                .HasMaxLength(20)
                .IsRequired(false);

            info.Property(i=>i.DateOfBirth)
                .HasColumnName("DateOfBirth")
                .IsRequired(false);
        });
    }
}