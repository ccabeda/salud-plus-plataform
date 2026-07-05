using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Persistence.Configurations
{
    public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.ToTable("Clinics");

            // Primary Key
            builder.HasKey(c => c.Id);

            // Properties
            builder.Property(c => c.Name)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(c => c.Venue)
                   .HasMaxLength(250)
                   .IsRequired();

            builder.Property(c => c.PhoneNumber)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(c => c.AdminId)
                   .IsRequired();


            // Relación: Una Clínica tiene muchos ClinicMedicines
             builder.HasMany(c => c.ClinicMedicines)
                .WithOne(cm => cm.Clinic)
                .HasForeignKey(cm => cm.ClinicId);
        }
    }
}
