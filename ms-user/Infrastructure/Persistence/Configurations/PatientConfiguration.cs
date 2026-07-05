using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> entity)
    {
        entity.ToTable("Patients");

        entity.HasKey(patient => patient.Id);

        entity.Property(patient => patient.HealthInsurance)
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(patient => patient.Points)
            .IsRequired();

        entity.Property(patient => patient.Level)
            .IsRequired()
            .HasMaxLength(50);

        entity.HasIndex(patient => patient.UserId)
            .IsUnique();
    }
}
