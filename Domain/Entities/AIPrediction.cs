using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class AIPrediction
    {
        [Key]
        public int PredictionId { get; set; }
        public DateTime PredictionDate { get; set; }
        public int PredictedDemand { get; set; }
        public int ConfigId { get; set; }
        public string Region { get; set; }
        public string PredictionModel { get; set; }
        public string Notes { get; set; }

        // Navigation properties
        public VehicleConfiguration VehicleConfiguration { get; set; }
    }
}

