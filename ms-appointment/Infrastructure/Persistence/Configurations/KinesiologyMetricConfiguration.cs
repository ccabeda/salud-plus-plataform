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
    public class KinesiologyMetricConfiguration : IEntityTypeConfiguration<KinesiologyMetric>
    {
        public void Configure(EntityTypeBuilder<KinesiologyMetric> builder)
        {
            builder.ToTable("KinesiologyMetric", t => {
                t.HasCheckConstraint("CK_Kinesiology_Pain", "[PainScale] >= 1 AND [PainScale] <= 10");
                t.HasCheckConstraint("CK_Kinesiology_Motion", "[RangeOfMotion] >= 0 AND [RangeOfMotion] <= 100");
                t.HasCheckConstraint("CK_Kinesiology_Strength", "[MuscleStrength] >= 1 AND [MuscleStrength] <= 5");
            });
            builder.HasKey(k => k.Id);

            builder.Property(k => k.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()")
                .IsRequired();

            builder.HasIndex(k => k.SessionId);
            builder.Property(k => k.SessionId).IsRequired();
            builder.HasOne(k => k.Session)
                .WithOne()
                .HasForeignKey<KinesiologyMetric>(k => k.SessionId)
                .IsRequired();

            builder.Property(k => k.PainScale)
                .IsRequired();

            builder.Property(k => k.RangeOfMotion)
               .IsRequired();

            builder.Property(k => k.MuscleStrength)
                .IsRequired();

            builder.Property(k => k.Gait)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(k => k.Edema)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
            
            builder.Property(k => k.FunctionalTest)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(k => k.FunctionalTestResult)
                .HasMaxLength(500);

            builder.HasData(
                new KinesiologyMetric { 
                    Id = Guid.Parse("B0000001-0000-0000-0000-000000000001"), 
                    SessionId = Guid.Parse("A0000001-0000-0000-0000-000000000001"), 
                    PainScale = 8, 
                    RangeOfMotion = 40.0, 
                    MuscleStrength = 2, 
                    Gait = KinesiologyMetricEnums.Gait.NonFunctional, 
                    Edema = KinesiologyMetricEnums.Edema.Grade3, 
                    FunctionalTest = KinesiologyMetricEnums.FunctionalTests.TimedUpAndGo,
                    FunctionalTestResult = "28 segundos" },

                new KinesiologyMetric { 
                    Id = Guid.Parse("B0000001-0000-0000-0000-000000000002"), 
                    SessionId = Guid.Parse("A0000001-0000-0000-0000-000000000002"), 
                    PainScale = 6, 
                    RangeOfMotion = 55.0, 
                    MuscleStrength = 3, 
                    Gait = KinesiologyMetricEnums.Gait.WalkerAssisted, 
                    Edema = KinesiologyMetricEnums.Edema.Grade2, 
                    FunctionalTest = KinesiologyMetricEnums.FunctionalTests.TimedUpAndGo, 
                    FunctionalTestResult = "22 segundos" },

                new KinesiologyMetric { 
                    Id = Guid.Parse("B0000001-0000-0000-0000-000000000003"), 
                    SessionId = Guid.Parse("A0000001-0000-0000-0000-000000000003"), 
                    PainScale = 5, 
                    RangeOfMotion = 60.0, 
                    MuscleStrength = 3, 
                    Gait = KinesiologyMetricEnums.Gait.WalkerAssisted, 
                    Edema = KinesiologyMetricEnums.Edema.Grade2, 
                    FunctionalTest = KinesiologyMetricEnums.FunctionalTests.SixMinutesWalkTest, 
                    FunctionalTestResult = "180 metros" },

                new KinesiologyMetric { 
                    Id = Guid.Parse("B0000001-0000-0000-0000-000000000004"), 
                    SessionId = Guid.Parse("A0000001-0000-0000-0000-000000000004"), 
                    PainScale = 7, 
                    RangeOfMotion = 50.0, 
                    MuscleStrength = 2, 
                    Gait = KinesiologyMetricEnums.Gait.Limping, 
                    Edema = KinesiologyMetricEnums.Edema.Grade3, 
                    FunctionalTest = KinesiologyMetricEnums.FunctionalTests.SixMinutesWalkTest, 
                    FunctionalTestResult = "140 metros" },

                new KinesiologyMetric { 
                    Id = Guid.Parse("B0000001-0000-0000-0000-000000000005"), 
                    SessionId = Guid.Parse("A0000001-0000-0000-0000-000000000005"), 
                    PainScale = 4, 
                    RangeOfMotion = 70.0, 
                    MuscleStrength = 4, 
                    Gait = KinesiologyMetricEnums.Gait.CaneAssisted, 
                    Edema = KinesiologyMetricEnums.Edema.Grade1, 
                    FunctionalTest = KinesiologyMetricEnums.FunctionalTests.BergBalanceScale, 
                    FunctionalTestResult = "42/56 puntos" },

                new KinesiologyMetric { 
                    Id = Guid.Parse("B0000001-0000-0000-0000-000000000006"), 
                    SessionId = Guid.Parse("A0000001-0000-0000-0000-000000000006"), 
                    PainScale = 3, 
                    RangeOfMotion = 75.0, 
                    MuscleStrength = 4, 
                    Gait = KinesiologyMetricEnums.Gait.CaneAssisted, 
                    Edema = KinesiologyMetricEnums.Edema.None, 
                    FunctionalTest = KinesiologyMetricEnums.FunctionalTests.BergBalanceScale, 
                    FunctionalTestResult = "48/56 puntos" }
            );
        }
    }
}
