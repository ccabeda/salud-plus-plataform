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
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.Id);

            builder.HasIndex(p => p.AppointmentId)
                   .IsUnique();

            builder.Property(p => p.AppointmentAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.PaidAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Discount)
                   .HasColumnType("decimal(18,2)");

            builder.HasOne(p => p.Clinic)
                   .WithMany(c => c.Payments)
                   .HasForeignKey(p => p.ClinicId)
                   .OnDelete(DeleteBehavior.Cascade);
        }


    }
}
