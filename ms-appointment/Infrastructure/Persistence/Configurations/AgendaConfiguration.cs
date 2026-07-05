using Domain.Entities;
using Domain.Enum;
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

            builder.HasData(
                new Agenda {
                    Id = 1,
                    ProfessionalId = 1,
                    WeekDay = WeekDays.Monday,
                    StartHour = new TimeOnly(8,0),
                    EndHour = new TimeOnly(16,0),
                },
                new Agenda
                {
                    Id = 2,
                    ProfessionalId = 1,
                    WeekDay = WeekDays.Friday,
                    StartHour = new TimeOnly(17, 0),
                    EndHour = new TimeOnly(22, 0),
                },
                new Agenda
                {
                    Id = 3,
                    ProfessionalId = 2,
                    WeekDay = WeekDays.Thursday,
                    StartHour = new TimeOnly(8, 0),
                    EndHour = new TimeOnly(16, 0),
                },
                new Agenda
                {
                    Id = 4,
                    ProfessionalId = 2,
                    WeekDay = WeekDays.Thursday,
                    StartHour = new TimeOnly(17, 0),
                    EndHour = new TimeOnly(22, 0),
                },
                new Agenda
                {
                    Id = 5,
                    ProfessionalId = 3,
                    WeekDay = WeekDays.Wednesday,
                    StartHour = new TimeOnly(17, 0),
                    EndHour = new TimeOnly(22, 0),
                },
                new Agenda
                {
                    Id = 6,
                    ProfessionalId = 3,
                    WeekDay = WeekDays.Friday,
                    StartHour = new TimeOnly(8, 0),
                    EndHour = new TimeOnly(16, 0),
                },
                new Agenda
                {
                    Id = 7,
                    ProfessionalId = 4,
                    WeekDay = WeekDays.Monday,
                    StartHour = new TimeOnly(17, 0),
                    EndHour = new TimeOnly(22, 0),
                },
                new Agenda
                {
                    Id = 8,
                    ProfessionalId = 4,
                    WeekDay = WeekDays.Wednesday,
                    StartHour = new TimeOnly(8, 0),
                    EndHour = new TimeOnly(16, 0),
                },
                new Agenda { Id = 1009, ProfessionalId = 5, WeekDay = WeekDays.Monday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1010, ProfessionalId = 5, WeekDay = WeekDays.Tuesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1011, ProfessionalId = 5, WeekDay = WeekDays.Wednesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1012, ProfessionalId = 5, WeekDay = WeekDays.Thursday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1013, ProfessionalId = 5, WeekDay = WeekDays.Friday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1014, ProfessionalId = 6, WeekDay = WeekDays.Monday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1015, ProfessionalId = 6, WeekDay = WeekDays.Tuesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1016, ProfessionalId = 6, WeekDay = WeekDays.Wednesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1017, ProfessionalId = 6, WeekDay = WeekDays.Thursday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1018, ProfessionalId = 6, WeekDay = WeekDays.Friday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1019, ProfessionalId = 7, WeekDay = WeekDays.Monday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1020, ProfessionalId = 7, WeekDay = WeekDays.Tuesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1021, ProfessionalId = 7, WeekDay = WeekDays.Wednesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1022, ProfessionalId = 7, WeekDay = WeekDays.Thursday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1023, ProfessionalId = 7, WeekDay = WeekDays.Friday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1024, ProfessionalId = 8, WeekDay = WeekDays.Monday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1025, ProfessionalId = 8, WeekDay = WeekDays.Tuesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1026, ProfessionalId = 8, WeekDay = WeekDays.Wednesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1027, ProfessionalId = 8, WeekDay = WeekDays.Thursday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1028, ProfessionalId = 8, WeekDay = WeekDays.Friday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1029, ProfessionalId = 9, WeekDay = WeekDays.Monday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1030, ProfessionalId = 9, WeekDay = WeekDays.Tuesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1031, ProfessionalId = 9, WeekDay = WeekDays.Wednesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1032, ProfessionalId = 9, WeekDay = WeekDays.Thursday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1033, ProfessionalId = 9, WeekDay = WeekDays.Friday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1034, ProfessionalId = 10, WeekDay = WeekDays.Monday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1035, ProfessionalId = 10, WeekDay = WeekDays.Tuesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1036, ProfessionalId = 10, WeekDay = WeekDays.Wednesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1037, ProfessionalId = 10, WeekDay = WeekDays.Thursday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1038, ProfessionalId = 10, WeekDay = WeekDays.Friday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1039, ProfessionalId = 11, WeekDay = WeekDays.Monday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1040, ProfessionalId = 11, WeekDay = WeekDays.Tuesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1041, ProfessionalId = 11, WeekDay = WeekDays.Wednesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1042, ProfessionalId = 11, WeekDay = WeekDays.Thursday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1043, ProfessionalId = 11, WeekDay = WeekDays.Friday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1044, ProfessionalId = 12, WeekDay = WeekDays.Monday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1045, ProfessionalId = 12, WeekDay = WeekDays.Tuesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1046, ProfessionalId = 12, WeekDay = WeekDays.Wednesday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1047, ProfessionalId = 12, WeekDay = WeekDays.Thursday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) },
                new Agenda { Id = 1048, ProfessionalId = 12, WeekDay = WeekDays.Friday, StartHour = new TimeOnly(9, 0), EndHour = new TimeOnly(13, 0) });
        }
    }
}

