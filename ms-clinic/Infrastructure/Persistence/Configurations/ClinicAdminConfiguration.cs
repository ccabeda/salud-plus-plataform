using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ClinicAdminConfiguration : IEntityTypeConfiguration<ClinicAdmin>
{
    public void Configure(EntityTypeBuilder<ClinicAdmin> builder)
    {
        builder.ToTable("ClinicAdmins");

        builder.HasKey(ca => ca.Id);

        builder.Property(ca => ca.AdminId)
            .IsRequired();

        builder.HasIndex(ca => new { ca.ClinicId, ca.AdminId })
            .IsUnique();

        builder.HasOne(ca => ca.Clinic)
            .WithMany(c => c.ClinicAdmins)
            .HasForeignKey(ca => ca.ClinicId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
