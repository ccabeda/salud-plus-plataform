using Domain.Entities;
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

            builder.HasData(

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000001"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 4, 6, 8, 0, 0), EndAt = new DateTime(2026, 4, 6, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000002"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 4, 13, 8, 0, 0), EndAt = new DateTime(2026, 4, 13, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000003"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 4, 20, 8, 0, 0), EndAt = new DateTime(2026, 4, 20, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000004"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 4, 27, 8, 0, 0), EndAt = new DateTime(2026, 4, 27, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000005"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 5, 4, 8, 0, 0), EndAt = new DateTime(2026, 5, 4, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000006"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 5, 11, 8, 0, 0), EndAt = new DateTime(2026, 5, 11, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000007"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 19, 17, 0, 0), EndAt = new DateTime(2026, 6, 19, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000008"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 7, 3, 17, 0, 0), EndAt = new DateTime(2026, 7, 3, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },

                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000001"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 4, 9, 8, 0, 0), EndAt = new DateTime(2026, 4, 9, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000002"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 4, 16, 8, 0, 0), EndAt = new DateTime(2026, 4, 16, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000003"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 4, 23, 8, 0, 0), EndAt = new DateTime(2026, 4, 23, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000004"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 4, 30, 8, 0, 0), EndAt = new DateTime(2026, 4, 30, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000005"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 5, 7, 8, 0, 0), EndAt = new DateTime(2026, 5, 7, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000006"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 5, 14, 8, 0, 0), EndAt = new DateTime(2026, 5, 14, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },

                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000007"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 18, 8, 0, 0), EndAt = new DateTime(2026, 6, 18, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000008"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 8, 0, 0), EndAt = new DateTime(2026, 7, 2, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000009"), PatientId = 1, ProfessionalId = 3, StartAt = new DateTime(2026, 6, 19, 8, 0, 0), EndAt = new DateTime(2026, 6, 19, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000010"), PatientId = 1, ProfessionalId = 3, StartAt = new DateTime(2026, 6, 19, 8, 30, 0), EndAt = new DateTime(2026, 6, 19, 9, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },

                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000009"), PatientId = 2, ProfessionalId = 3, StartAt = new DateTime(2026, 6, 19, 9, 0, 0), EndAt = new DateTime(2026, 6, 19, 9, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000011"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 19, 17, 0, 0), EndAt = new DateTime(2026, 6, 19, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000010"), PatientId = 2, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 19, 17, 30, 0), EndAt = new DateTime(2026, 6, 19, 18, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000012"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 22, 8, 0, 0), EndAt = new DateTime(2026, 6, 22, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000013"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 22, 8, 30, 0), EndAt = new DateTime(2026, 6, 22, 9, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000011"), PatientId = 2, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 22, 9, 0, 0), EndAt = new DateTime(2026, 6, 22, 9, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000012"), PatientId = 2, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 22, 9, 30, 0), EndAt = new DateTime(2026, 6, 22, 10, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000014"), PatientId = 1, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 22, 17, 0, 0), EndAt = new DateTime(2026, 6, 22, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000015"), PatientId = 1, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 22, 17, 30, 0), EndAt = new DateTime(2026, 6, 22, 18, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000013"), PatientId = 2, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 22, 18, 0, 0), EndAt = new DateTime(2026, 6, 22, 18, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000014"), PatientId = 2, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 22, 18, 30, 0), EndAt = new DateTime(2026, 6, 22, 19, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000016"), PatientId = 1, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 24, 8, 0, 0), EndAt = new DateTime(2026, 6, 24, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000017"), PatientId = 1, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 24, 8, 30, 0), EndAt = new DateTime(2026, 6, 24, 9, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000015"), PatientId = 2, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 24, 9, 0, 0), EndAt = new DateTime(2026, 6, 24, 9, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000016"), PatientId = 2, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 24, 9, 30, 0), EndAt = new DateTime(2026, 6, 24, 10, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },


                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000018"), PatientId = 1, ProfessionalId = 3, StartAt = new DateTime(2026, 6, 24, 17, 0, 0), EndAt = new DateTime(2026, 6, 24, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000019"), PatientId = 1, ProfessionalId = 3, StartAt = new DateTime(2026, 6, 24, 17, 30, 0), EndAt = new DateTime(2026, 6, 24, 18, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000017"), PatientId = 2, ProfessionalId = 3, StartAt = new DateTime(2026, 6, 24, 18, 0, 0), EndAt = new DateTime(2026, 6, 24, 18, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000018"), PatientId = 2, ProfessionalId = 3, StartAt = new DateTime(2026, 6, 24, 18, 30, 0), EndAt = new DateTime(2026, 6, 24, 19, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000020"), PatientId = 1, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 25, 8, 0, 0), EndAt = new DateTime(2026, 6, 25, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000021"), PatientId = 1, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 25, 8, 30, 0), EndAt = new DateTime(2026, 6, 25, 9, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000019"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 25, 9, 0, 0), EndAt = new DateTime(2026, 6, 25, 9, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000020"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 25, 9, 30, 0), EndAt = new DateTime(2026, 6, 25, 10, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000022"), PatientId = 1, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 25, 17, 0, 0), EndAt = new DateTime(2026, 6, 25, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000023"), PatientId = 1, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 25, 17, 30, 0), EndAt = new DateTime(2026, 6, 25, 18, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000021"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 25, 18, 0, 0), EndAt = new DateTime(2026, 6, 25, 18, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000022"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 6, 25, 18, 30, 0), EndAt = new DateTime(2026, 6, 25, 19, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000024"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 29, 8, 0, 0), EndAt = new DateTime(2026, 6, 29, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000025"), PatientId = 1, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 29, 8, 30, 0), EndAt = new DateTime(2026, 6, 29, 9, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000023"), PatientId = 2, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 29, 9, 0, 0), EndAt = new DateTime(2026, 6, 29, 9, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000024"), PatientId = 2, ProfessionalId = 1, StartAt = new DateTime(2026, 6, 29, 9, 30, 0), EndAt = new DateTime(2026, 6, 29, 10, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },


                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000026"), PatientId = 1, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 29, 17, 0, 0), EndAt = new DateTime(2026, 6, 29, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000027"), PatientId = 1, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 29, 17, 30, 0), EndAt = new DateTime(2026, 6, 29, 18, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000025"), PatientId = 2, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 29, 18, 0, 0), EndAt = new DateTime(2026, 6, 29, 18, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000026"), PatientId = 2, ProfessionalId = 4, StartAt = new DateTime(2026, 6, 29, 18, 30, 0), EndAt = new DateTime(2026, 6, 29, 19, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000028"), PatientId = 1, ProfessionalId = 4, StartAt = new DateTime(2026, 7, 1, 8, 0, 0), EndAt = new DateTime(2026, 7, 1, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000029"), PatientId = 1, ProfessionalId = 4, StartAt = new DateTime(2026, 7, 1, 8, 30, 0), EndAt = new DateTime(2026, 7, 1, 9, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000027"), PatientId = 2, ProfessionalId = 4, StartAt = new DateTime(2026, 7, 1, 9, 0, 0), EndAt = new DateTime(2026, 7, 1, 9, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000028"), PatientId = 2, ProfessionalId = 4, StartAt = new DateTime(2026, 7, 1, 9, 30, 0), EndAt = new DateTime(2026, 7, 1, 10, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000030"), PatientId = 1, ProfessionalId = 3, StartAt = new DateTime(2026, 7, 1, 17, 0, 0), EndAt = new DateTime(2026, 7, 1, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000031"), PatientId = 1, ProfessionalId = 3, StartAt = new DateTime(2026, 7, 1, 17, 30, 0), EndAt = new DateTime(2026, 7, 1, 18, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000029"), PatientId = 2, ProfessionalId = 3, StartAt = new DateTime(2026, 7, 1, 18, 0, 0), EndAt = new DateTime(2026, 7, 1, 18, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000030"), PatientId = 2, ProfessionalId = 3, StartAt = new DateTime(2026, 7, 1, 18, 30, 0), EndAt = new DateTime(2026, 7, 1, 19, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000032"), PatientId = 1, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 8, 0, 0), EndAt = new DateTime(2026, 7, 2, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000033"), PatientId = 1, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 8, 30, 0), EndAt = new DateTime(2026, 7, 2, 9, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000031"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 9, 0, 0), EndAt = new DateTime(2026, 7, 2, 9, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000032"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 9, 30, 0), EndAt = new DateTime(2026, 7, 2, 10, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000034"), PatientId = 1, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 17, 0, 0), EndAt = new DateTime(2026, 7, 2, 17, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000035"), PatientId = 1, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 17, 30, 0), EndAt = new DateTime(2026, 7, 2, 18, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000033"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 18, 0, 0), EndAt = new DateTime(2026, 7, 2, 18, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000034"), PatientId = 2, ProfessionalId = 2, StartAt = new DateTime(2026, 7, 2, 18, 30, 0), EndAt = new DateTime(2026, 7, 2, 19, 0, 0), Asistence = true, PatientLevel = "Bronze", Free = false, Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000036"), PatientId = 1, ProfessionalId = 3, StartAt = new DateTime(2026, 7, 3, 8, 0, 0), EndAt = new DateTime(2026, 7, 3, 8, 30, 0), Asistence = true, PatientLevel = "Bronze", Free = false , Checked = true },

                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000035"), PatientId = 2, ProfessionalId = 3, StartAt = new DateTime(2026, 7, 3, 8, 30, 0), EndAt = new DateTime(2026, 7, 3, 9, 0, 0), Asistence = true, PatientLevel = "Silver", Free = false , Checked = true },

                new Appointment { Id = Guid.Parse("00000001-0000-0000-0000-000000000037"), PatientId = 2, ProfessionalId = 1, StartAt = new DateTime(2026, 7, 3, 17, 0, 0), EndAt = new DateTime(2026, 7, 3, 17, 30, 0), Asistence = false, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000036"), PatientId = 2, ProfessionalId = 1, StartAt = new DateTime(2026, 7, 3, 18, 0, 0), EndAt = new DateTime(2026, 7, 3, 18, 30, 0), Asistence = false, PatientLevel = "Silver", Free = false, Checked = true },

                // ════════════════════════════════════════════════════════
                // VIERNES 10/07/2026 
                // ════════════════════════════════════════════════════════
                // Paciente 2
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000037"), PatientId = 2, ProfessionalId = 3, StartAt = new DateTime(2026, 7, 10, 8, 0, 0), EndAt = new DateTime(2026, 7, 10, 8, 30, 0), Asistence = false, PatientLevel = "Bronze", Free = false, Checked = true },
                new Appointment { Id = Guid.Parse("00000002-0000-0000-0000-000000000038"), PatientId = 2, ProfessionalId = 1, StartAt = new DateTime(2026, 7, 10, 17, 0, 0), EndAt = new DateTime(2026, 7, 10, 17, 30, 0), Asistence = false, PatientLevel = "Bronze", Free = false, Checked = true }
                );
        }
    }
}
