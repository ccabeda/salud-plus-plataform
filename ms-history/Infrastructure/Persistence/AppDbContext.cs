using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<ExerciseContent> ExerciseContents { get; set; }
        public DbSet<MedicalHistory> MedicalHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AuditLog");
                entity.HasKey(e => e.Id);

            });

            modelBuilder.Entity<Exercise>(entity =>
            {
                entity.ToTable("Exercise");
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Content)
                    .WithOne(c => c.Exercise)
                    .HasForeignKey<ExerciseContent>(c => c.ExerciseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.MedicalHistories)
                    .WithOne(s => s.Exercise)
                    .HasForeignKey(s => s.ExerciseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ExerciseContent>(entity =>
            {
                entity.ToTable("ExerciseContent");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Configuration).IsRequired();
                entity.HasIndex(e => e.ExerciseId).IsUnique();
            });

            modelBuilder.Entity<MedicalHistory>(entity =>
            {
                entity.ToTable("MedicalHistory");
                entity.HasKey(e => e.Id);
            });
        }
    }
}
