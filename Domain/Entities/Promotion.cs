using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Promotion
    {
        [Key]
        public int PromotionId { get; set; }
        public string PromotionName { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? DiscountAmount { get; set; }
        public int? AppliesToConfigId { get; set; }
        public int? AppliesToDealerId { get; set; }

        // Navigation properties
        public VehicleConfiguration VehicleConfiguration { get; set; }
        public Dealer Dealer { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}

