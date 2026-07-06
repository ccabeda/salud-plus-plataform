using Domain.Entities;
using Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointment");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()")
                .IsRequired();

            builder.HasIndex(a => a.PatientId);
            builder.Property(a => a.PatientId)
                .IsRequired();

            builder.HasIndex(a => a.ProfessionalId);
            builder.Property(a => a.ProfessionalId)
                .IsRequired();

            builder.HasIndex(a => new { a.PatientId, a.ProfessionalId });

            builder.Property(a => a.StartAt)
                .IsRequired();

            builder.Property(a => a.EndAt)
                .IsRequired();

            builder.Property(a => a.Asistence)
                .IsRequired();

            builder.Property(a => a.PatientLevel)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.Free)
                .IsRequired();

            builder.Property(a => a.IsPaid)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(a => a.PaidAt)
                .IsRequired(false);

            builder.HasData(AppointmentSeedData.Items);
        }
    }
}

