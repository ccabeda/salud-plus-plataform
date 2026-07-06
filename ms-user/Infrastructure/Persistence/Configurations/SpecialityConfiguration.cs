using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class SpecialityConfiguration : IEntityTypeConfiguration<Speciality>
{
    public void Configure(EntityTypeBuilder<Speciality> entity)
    {
        entity.ToTable("Specialities");

        entity.HasKey(speciality => speciality.Id);

        entity.Property(speciality => speciality.Name)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(speciality => speciality.Description)
            .IsRequired()
            .HasMaxLength(300);

        entity.Property(p => p.Price)
            .HasPrecision(18, 2)
            .HasDefaultValue(30000.00m);

        entity.HasOne(speciality => speciality.Discipline)
            .WithMany(discipline => discipline.Specialities)
            .HasForeignKey(speciality => speciality.DisciplineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
