using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class VehicleConfigFeature
    {
        [Key]
        public int ConfigId { get; set; }
        public int FeatureId { get; set; }

        // Navigation properties
        public VehicleConfiguration VehicleConfiguration { get; set; }
        public VehicleFeature VehicleFeature { get; set; }
    }
}

