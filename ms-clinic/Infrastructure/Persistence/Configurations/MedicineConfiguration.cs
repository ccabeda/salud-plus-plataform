using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
{
    public void Configure(EntityTypeBuilder<Medicine> builder)
    {
        builder.ToTable("Medicines");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(m => m.Concentration)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(m => m.Unit)
            .HasConversion<string>()
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(m => m.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasMany(m => m.ClinicMedicines)
            .WithOne(cm => cm.Medicine)
            .HasForeignKey(cm => cm.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
