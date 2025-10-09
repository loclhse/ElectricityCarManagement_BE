using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class DealerInventory
    {
        [Key]
        public int InventoryId { get; set; }
        public int DealerId { get; set; }
        public int ConfigId { get; set; }
        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; }

        // Navigation properties
        public Dealer Dealer { get; set; }
        public VehicleConfiguration VehicleConfiguration { get; set; }
    }
}

