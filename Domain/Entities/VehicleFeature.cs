using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class VehicleFeature
    {
        [Key]
        public int FeatureId { get; set; }
        public string FeatureName { get; set; }
        public string Description { get; set; }

        // Navigation properties
        public ICollection<VehicleConfigFeature> VehicleConfigFeatures { get; set; }
    }
}

