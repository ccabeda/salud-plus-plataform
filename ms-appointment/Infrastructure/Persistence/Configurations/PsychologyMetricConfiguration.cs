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
    public class PsychologyMetricConfiguration : IEntityTypeConfiguration<PsychologyMetric>
    {
        public void Configure(EntityTypeBuilder<PsychologyMetric> builder)
        {
            builder.ToTable("PsychologyMetric", t => {
                t.HasCheckConstraint("CK_Psychology_Mood", "[MoodScale] >= 1 AND [MoodScale] <= 10");
                t.HasCheckConstraint("CK_Psychology_Anxyety", "[AnxietyLevel] >= 1 AND [AnxietyLevel] <= 10");
            });

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()")
                .IsRequired();

            builder.HasIndex(p => p.SessionId);
            builder.Property(p => p.SessionId).IsRequired();
            builder.HasOne(s => s.Session)
                .WithOne()
                .HasForeignKey<PsychologyMetric>(p => p.SessionId)
                .IsRequired();

            builder.Property(p => p.MoodScale)
                .IsRequired();

            builder.Property(p => p.AnxietyLevel)
                .IsRequired();

            builder.Property(p => p.TaskCompletion)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

        }
    }
}
