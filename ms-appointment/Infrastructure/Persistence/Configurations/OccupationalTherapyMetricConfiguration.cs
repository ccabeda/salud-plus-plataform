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
    public class OccupationalTherapyMetricConfiguration : IEntityTypeConfiguration<OccupationalTherapyMetric>
    {
        public void Configure(EntityTypeBuilder<OccupationalTherapyMetric> builder)
        {
            builder.ToTable("OccupationalTherapyMetric", t =>
                t.HasCheckConstraint("CK_Occupational_Independence", "[IndependenceScale] >= 1 AND [IndependenceScale] <= 10")
            );

            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()")
                .IsRequired();

            builder.HasIndex(o => o.SessionId);
            builder.Property(o => o.SessionId).IsRequired();
            builder.HasOne(s => s.Session)
                .WithOne()
                .HasForeignKey<OccupationalTherapyMetric>(o => o.SessionId)
                .IsRequired();

            builder.Property(o => o.IndependenceScale)
                .IsRequired();

            builder.Property(o => o.FineMotorSkills)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(o => o.GrossMotorSkills)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(o => o.Attention)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(o => o.Memory)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(o => o.Orientation)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.HasData(
                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000001"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000001"), 
                    IndependenceScale = 3, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Nonfunctional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Disoriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Altered, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Altered },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000002"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000002"), 
                    IndependenceScale = 5, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Oriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Altered, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Altered },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000003"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000003"), 
                    IndependenceScale = 5, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional,
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Oriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Altered },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000004"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000004"), 
                    IndependenceScale = 3, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Nonfunctional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Semifunctional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Disoriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Altered, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Altered },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000005"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000005"), 
                    IndependenceScale = 7, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Oriented, 
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved },

                new OccupationalTherapyMetric { 
                    Id = Guid.Parse("B0000002-0000-0000-0000-000000000006"), 
                    SessionId = Guid.Parse("A0000002-0000-0000-0000-000000000006"), 
                    IndependenceScale = 8, 
                    FineMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional, 
                    GrossMotorSkills = OccupationalTherapyMetricEnums.MotorSkills.Functional, 
                    Orientation = OccupationalTherapyMetricEnums.Orientation.Oriented,
                    Attention = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved, 
                    Memory = OccupationalTherapyMetricEnums.CognitiveProcess.Preserved }
            );
        }
    }
}
