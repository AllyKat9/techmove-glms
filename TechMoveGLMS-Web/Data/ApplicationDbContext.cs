using Microsoft.EntityFrameworkCore;
using TechMoveGLMS_Web.Models;

namespace TechMoveGLMS_Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seeded some sample data
            modelBuilder.Entity<Client>().HasData(
                new Client { Id = 1, Name = "ComputeHer SA", ContactDetails = "john@computeher.co.za", Region = "Johannesburg" },
                new Client { Id = 2, Name = "Global Freight Ltd", ContactDetails = "admin@globalfreight.com", Region = "Cape Town" }
            );

            modelBuilder.Entity<Contract>().HasData(
                new Contract { Id = 1, ClientId = 1, StartDate = new DateTime(2025, 10, 19), EndDate = new DateTime(2026, 10, 19), Status = ContractStatus.Active, ServiceLevel = ServiceLevel.Premium },
                new Contract { Id = 2, ClientId = 2, StartDate = new DateTime(2025, 4, 19), EndDate = new DateTime(2026, 4, 18), Status = ContractStatus.Expired, ServiceLevel = ServiceLevel.Basic }
            );
        }
    }
}
