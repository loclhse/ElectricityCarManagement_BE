using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class ManufacturerInventory
    {
        [Key]
        public int ManufacturerInventoryId { get; set; }
        public int ConfigId { get; set; }
        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; }

        // Navigation properties
        public VehicleConfiguration VehicleConfiguration { get; set; }
    }
}

