
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Agenda> Agendas { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<KinesiologyMetric> KinesiologyMetrics { get; set; }
        public DbSet<OccupationalTherapyMetric> OccupationalTherapyMetrics { get; set; }
        public DbSet<SpeechTherapyMetric> SpeechTherapyMetrics { get; set; }
        public DbSet<PsychologyMetric> PsychologyMetrics { get; set; }
        public DbSet<AttachedFile> AttachedFiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}