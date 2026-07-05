using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class DisciplineConfiguration : IEntityTypeConfiguration<Discipline>
{
    public void Configure(EntityTypeBuilder<Discipline> entity)
    {
        entity.ToTable("Disciplines");

        entity.HasKey(discipline => discipline.Id);

        entity.Property(discipline => discipline.Name)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(discipline => discipline.Description)
            .IsRequired()
            .HasMaxLength(300);
    }
}
