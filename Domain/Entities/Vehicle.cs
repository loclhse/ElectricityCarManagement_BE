using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }
        public string ModelName { get; set; }
        public string Version { get; set; }
        public int Year { get; set; }
        public string Description { get; set; }

        // Navigation properties
        public ICollection<VehicleConfiguration> VehicleConfigurations { get; set; }
    }
}

