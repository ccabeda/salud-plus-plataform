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

            builder.HasData(KinesiologyMetricSeedData.Items);
        }
    }
}

