using Infrastructure.Persistence.Seeds;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder) 
        {
            builder.ToTable("Session");

            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()")
                .IsRequired();

            builder.HasIndex(s => s.AppointmentId);
            builder.Property(s => s.AppointmentId).IsRequired();
            builder.HasOne(s => s.Appointment)
                .WithOne(a => a.Session)
                .HasForeignKey<Session>(s => s.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(s => s.Result)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(s => s.Observations)
                .HasMaxLength(500);


            builder.Property(s => s.GeneralEvolution)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(s => s.Discipline)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.HasData(SessionSeedData.Items);
        }
    }
}

