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
    public class AgendaConfiguration : IEntityTypeConfiguration<Agenda>
    {
        public void Configure(EntityTypeBuilder<Agenda> builder)
        {
            builder.ToTable("Agenda");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd()
                .IsRequired();

            builder.HasIndex(a => a.ProfessionalId);
            builder.Property(a => a.ProfessionalId)
                .IsRequired();

            builder.Property(a => a.StartHour)
                .IsRequired();

            builder.Property(a => a.EndHour)
                .IsRequired();

            builder.HasIndex(a => a.WeekDay);
            builder.Property(a => a.WeekDay)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.HasData(AgendaSeedData.Items);
        }
    }
}


