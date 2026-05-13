using IExpertTravel.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IExpertTravel.Infrastucture.Presistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<WaitlistEntry> WaitlistEntries { get; set; }
    }
}
