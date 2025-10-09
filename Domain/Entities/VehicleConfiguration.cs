using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class VehicleConfiguration
    {
        [Key]
        public int ConfigId { get; set; }
        public int VehicleId { get; set; }
        public string Color { get; set; }
        public decimal BatteryCapacity { get; set; }
        public int RangeKm { get; set; }
        public int MotorPowerKw { get; set; }
        public int SeatingCapacity { get; set; }
        public decimal BasePrice { get; set; }

        // Navigation properties
        public Vehicle Vehicle { get; set; }
        public ICollection<VehicleConfigFeature> VehicleConfigFeatures { get; set; }
        public ICollection<Price> Prices { get; set; }
        public ICollection<Promotion> Promotions { get; set; }
        public ICollection<Quotation> Quotations { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<TestDrive> TestDrives { get; set; }
        public ICollection<DealerInventory> DealerInventories { get; set; }
        public ICollection<ManufacturerInventory> ManufacturerInventories { get; set; }
        public ICollection<AIPrediction> AIPredictions { get; set; }
    }
}

