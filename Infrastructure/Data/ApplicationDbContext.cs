using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        // public DbSet<Dealer> Dealers { get; set; }
        // public DbSet<Vehicle> Vehicles { get; set; }
        // public DbSet<VehicleConfiguration> VehicleConfigurations { get; set; }
        // public DbSet<VehicleFeature> VehicleFeatures { get; set; }
        // public DbSet<VehicleConfigFeature> VehicleConfigFeatures { get; set; }
        // public DbSet<Price> Prices { get; set; }
        // public DbSet<Promotion> Promotions { get; set; }
        // public DbSet<Customer> Customers { get; set; }
        // public DbSet<Quotation> Quotations { get; set; }
        // public DbSet<Order> Orders { get; set; }
        // public DbSet<SalesContract> SalesContracts { get; set; }
        // public DbSet<TestDrive> TestDrives { get; set; }
        // public DbSet<FeedbackComplaint> FeedbackComplaints { get; set; }
        // public DbSet<DealerInventory> DealerInventories { get; set; }
        // public DbSet<ManufacturerInventory> ManufacturerInventories { get; set; }
        // public DbSet<DealerContract> DealerContracts { get; set; }
        // public DbSet<SalesTarget> SalesTargets { get; set; }
        // public DbSet<Payment> Payments { get; set; }
        // public DbSet<Debt> Debts { get; set; }
        // public DbSet<SalesReport> SalesReports { get; set; }
        // public DbSet<AIPrediction> AIPredictions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}

