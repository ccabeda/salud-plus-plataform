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
    public class ClinicMedicineConfiguration : IEntityTypeConfiguration<ClinicMedicine>
    {
        public void Configure(EntityTypeBuilder<ClinicMedicine> builder)
        {
            builder.ToTable("ClinicMedicines");

            // Primary Key
            builder.HasKey(cm => cm.Id);

            // Properties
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

            // Relationship with Clinic
            builder.HasOne(cm => cm.Clinic)
                   .WithMany(c => c.ClinicMedicines)
                   .HasForeignKey(cm => cm.ClinicId);

            // Relationship with Medicine
            builder.HasOne(cm => cm.Medicine)
                   .WithMany(m => m.ClinicMedicines)
                   .HasForeignKey(cm => cm.MedicineId);

            
        }
    }
}