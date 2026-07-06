using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.ToTable("Clinics");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.Venue)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasMany(c => c.ClinicAdmins)
            .WithOne(ca => ca.Clinic)
            .HasForeignKey(ca => ca.ClinicId);

        builder.HasMany(c => c.ClinicMedicines)
            .WithOne(cm => cm.Clinic)
            .HasForeignKey(cm => cm.ClinicId);

        builder.HasMany(c => c.Payments)
            .WithOne(p => p.Clinic)
            .HasForeignKey(p => p.ClinicId);
    }
}
