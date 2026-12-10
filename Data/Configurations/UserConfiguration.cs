using EShopWeb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopWeb.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("user", table=>
        {
            table.HasCheckConstraint(
                "ck_user_date_of_birth",
                "date_of_birth IS NULL OR date_of_birth <= CURRENT_DATE"
            );
        });

        builder.HasKey(u=>u.Id);

        builder.Property(u=>u.Id)
            .HasColumnName("id");

        builder.Property(u=>u.Email)
            .HasColumnName("email_adress")
            .HasMaxLength(254)
            .IsRequired();
        
        builder.Property(u=>u.PasswordHash)
            .HasColumnName("password_hash")
            .HasColumnType("text")
            .IsRequired();

        builder.OwnsOne(u=>u.UserInfo, info=>
        {
            info.Property(i=>i.Name)
                .HasColumnName("user_name")
                .HasMaxLength(30)
                .IsRequired();

            info.Property(i=>i.Surname)
                .HasColumnName("user_surname")
                .HasMaxLength(40)
                .IsRequired();

            info.Property(i=>i.TelephoneNumber)
                .HasColumnName("telephone")
                .HasMaxLength(20)
                .IsRequired(false);

            info.Property(i=>i.DateOfBirth)
                .HasColumnName("date_of_birth")
                .IsRequired(false);
        });
    }
}