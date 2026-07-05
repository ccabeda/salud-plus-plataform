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
    public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
    {
        public void Configure(EntityTypeBuilder<Medicine> builder)
        {
            builder.ToTable("Medicines");

            // Primary Key
            builder.HasKey(m => m.Id);

            // Properties
            builder.Property(m => m.Name)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(m => m.Concentration)
           .HasPrecision(18, 2) 
           .IsRequired();


            builder.Property(m => m.Unit)
           .HasConversion<string>() // Guarda "mg" o "g" en la BD
           .HasMaxLength(2)         // Ajusta según sea necesario
           .IsRequired();



            builder.Property(m => m.Description)
                   .HasMaxLength(500)
                   .IsRequired();

            // Relación 1 a muchos con ClinicMedicine
            builder.HasMany(m => m.ClinicMedicines)
                .WithOne(cm => cm.Medicine)
                .HasForeignKey(cm => cm.MedicineId)
                .OnDelete(DeleteBehavior.Restrict);
            // Restrict evita borrar un medicamento si una clínica lo tiene en stock
        }
    }
}
