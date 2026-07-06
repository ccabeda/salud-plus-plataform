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
    internal class SpeechTherapyMetricConfiguration : IEntityTypeConfiguration<SpeechTherapyMetric>
    {
        public void Configure(EntityTypeBuilder<SpeechTherapyMetric> builder)
        {
            builder.ToTable("SpeechTherapyMetric", t => 
                t.HasCheckConstraint("CK_Speech_Intelligibility", "[SpeechIntelligibility] >= 0 AND [SpeechIntelligibility] <= 100")
            );
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()")
                .IsRequired();

            builder.HasIndex(s => s.SessionId);
            builder.Property(s => s.SessionId).IsRequired();
            builder.HasOne(s => s.Session)
                .WithOne()
                .HasForeignKey<SpeechTherapyMetric>(s => s.SessionId)
                .IsRequired();

            builder.Property(s => s.SpeechIntelligibility)
                .IsRequired();

            builder.Property(s => s.Fluency)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(s => s.VocalPitch)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(s => s.SpeechRate)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(s => s.AuditoryComprehension)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

        }
    }
}
