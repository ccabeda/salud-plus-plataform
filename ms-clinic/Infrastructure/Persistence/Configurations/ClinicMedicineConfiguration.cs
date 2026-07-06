using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ClinicMedicineConfiguration : IEntityTypeConfiguration<ClinicMedicine>
{
    public void Configure(EntityTypeBuilder<ClinicMedicine> builder)
    {
        builder.ToTable("ClinicMedicines");

        builder.HasKey(cm => cm.Id);

        builder.Property(cm => cm.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(cm => cm.Stock)
            .IsRequired();

        builder.Property(cm => cm.MinStock)
            .IsRequired();

        builder.Property(cm => cm.ExpirationDate)
            .HasColumnType("date")
            .IsRequired();

        builder.HasOne(cm => cm.Clinic)
            .WithMany(c => c.ClinicMedicines)
            .HasForeignKey(cm => cm.ClinicId);

        builder.HasOne(cm => cm.Medicine)
            .WithMany(m => m.ClinicMedicines)
            .HasForeignKey(cm => cm.MedicineId);
    }
}
