using Microsoft.EntityFrameworkCore;
using ParkingManagementSystem.Models;

namespace ParkingManagementSystem.Data
{
    public class ParkingDbContext : DbContext, IDataBase
    {
        public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options)
        {
        }

        public DbSet<Site> Sites { get; set; } = null!;
        public DbSet<Tariff> Tariffs { get; set; } = null!;
        public DbSet<Ticket> Tickets { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Site>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Lat).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Long).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Tariff>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstHour).HasPrecision(18, 2);
                entity.Property(e => e.AdditionalHour).HasPrecision(18, 2);

                entity.HasOne(e => e.Site)
                      .WithMany(s => s.Tariffs)
                      .HasForeignKey(e => e.SiteId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PlateNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Price).HasPrecision(18, 2);
                entity.Property(e => e.Lat).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Long).IsRequired().HasMaxLength(50);

                entity.HasOne(e => e.Site)
                      .WithMany(s => s.Tickets)
                      .HasForeignKey(e => e.SiteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Tariff)
                      .WithMany(t => t.Tickets)
                      .HasForeignKey(e => e.TariffId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var siteA = new { Id = Guid.Parse("7c8d24cf-0f3c-4d3f-8014-0b44b0cbbc43"), Name = "Site A", Lat = "40.7128 N", Long = "74.0060 W" };
            var siteB = new { Id = Guid.Parse("4f0c3b03-2b0b-4a13-b4f2-3aa5e66d0c42"), Name = "Site B", Lat = "51.5074 N", Long = "0.1278 W" };
            var siteC = new { Id = Guid.Parse("9a1e5f7c-3d2b-4c8a-9f1e-6dd8a99e0c83"), Name = "Site C", Lat = "48.8566 N", Long = "2.3522 E" };

            modelBuilder.Entity<Site>().HasData(siteA, siteB, siteC);

            modelBuilder.Entity<Tariff>().HasData(
                new { Id = Guid.Parse("4f0c3b03-9b0b-4a13-b4f2-3aa5e66d0c42"), SiteId = siteA.Id, FirstHour = 5.00m, AdditionalHour = 3.00m },
                new { Id = Guid.Parse("8f0c3b03-9b0b-4a13-b4f2-3aa5e66d0c42"), SiteId = siteB.Id, FirstHour = 6.00m, AdditionalHour = 4.00m }
            );
        }

        public IEnumerable<Site> GetSites(Func<Site, bool>? filter)
        {
            return filter == null ? Sites.ToList() : Sites.AsEnumerable().Where(filter).ToList();
        }

        public IEnumerable<Tariff> GetTariffs(Func<Tariff, bool>? filter)
        {
            return filter == null ? Tariffs.ToList() : Tariffs.AsEnumerable().Where(filter).ToList();
        }

        public IEnumerable<Ticket> GetTickets(Func<Ticket, bool>? filter)
        {
            return filter == null ? Tickets.ToList() : Tickets.AsEnumerable().Where(filter).ToList();
        }

        public async Task SaveTicket(Ticket ticket)
        {
            await Tickets.AddAsync(ticket);
            await SaveChangesAsync();
        }
    }
}
