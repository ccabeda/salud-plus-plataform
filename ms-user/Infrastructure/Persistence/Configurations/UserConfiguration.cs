using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("Users");

        entity.Property(user => user.Name)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(user => user.Surname)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(user => user.Email)
            .HasMaxLength(150);

        entity.Property(user => user.UserName)
            .HasMaxLength(150);

        entity.Property(user => user.NormalizedEmail)
            .HasMaxLength(150);

        entity.Property(user => user.NormalizedUserName)
            .HasMaxLength(150);

        entity.HasIndex(user => user.Email)
            .IsUnique();

        entity.HasOne(user => user.Patient)
            .WithOne(patient => patient.User)
            .HasForeignKey<Patient>(patient => patient.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(user => user.Professional)
            .WithOne(professional => professional.User)
            .HasForeignKey<Professional>(professional => professional.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
