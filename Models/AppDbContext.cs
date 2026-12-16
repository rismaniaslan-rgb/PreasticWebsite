using Microsoft.EntityFrameworkCore;
using System;

namespace PreasticWeb.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<SiteSettings> SiteSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique emails
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ===== Seed default settings (single row, Id = 1) =====
            modelBuilder.Entity<SiteSettings>().HasData(new SiteSettings
            {
                Id = 1,
                PLAPrice = 1200000,
                PLASetupFee = 80000,
                ABSPrice = 1650000,
                ABSSetupFee = 100000,
                PETGPrice = 1800000,
                PETGSetupFee = 100000,
                NylonPrice = 2500000,
                NylonSetupFee = 120000,
                HourlyRate = 50000,
                FilamentMarkup = 20,
                // Fixed date — required for EF Core seed data (must be deterministic)
                LastUpdated = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }
    }
}