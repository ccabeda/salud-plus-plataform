using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProfessionalConfiguration : IEntityTypeConfiguration<Professional>
{
    public void Configure(EntityTypeBuilder<Professional> entity)
    {
        entity.ToTable("Professionals");

        entity.HasKey(professional => professional.Id);

        entity.Property(professional => professional.Licence)
            .IsRequired()
            .HasMaxLength(100);

        entity.HasIndex(professional => professional.UserId)
            .IsUnique();

        entity.HasOne(professional => professional.Speciality)
            .WithMany(speciality => speciality.Professionals)
            .HasForeignKey(professional => professional.SpecialityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
