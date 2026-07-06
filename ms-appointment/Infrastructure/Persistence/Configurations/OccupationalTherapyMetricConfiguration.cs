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

            builder.HasData(OccupationalTherapyMetricSeedData.Items);
        }
    }
}

