using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class SalesTarget
    {
        [Key]
        public int TargetId { get; set; }
        public int DealerId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal? ActualAmount { get; set; }

        // Navigation properties
        public Dealer Dealer { get; set; }
    }
}

