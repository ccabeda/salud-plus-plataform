using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class AttachedFileConfiguration : IEntityTypeConfiguration<AttachedFile>
    {
        public void Configure(EntityTypeBuilder<AttachedFile> builder)
        {
            builder.ToTable("AttachedFiles");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()")
                .IsRequired();

            builder.Property(a => a.Bytes)
                .IsRequired()
                .HasColumnType("VARBINARY(MAX)");

            builder.Property(a => a.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasOne(a => a.Session)
                .WithMany(s => s.AttachedFiles) 
                .HasForeignKey(a => a.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
