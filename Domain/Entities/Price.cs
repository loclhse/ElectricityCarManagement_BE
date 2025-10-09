using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Price
    {
        [Key]
        public int PriceId { get; set; }
        public int ConfigId { get; set; }
        public int DealerId { get; set; }
        public decimal SalePrice { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Navigation properties
        public VehicleConfiguration VehicleConfiguration { get; set; }
        public Dealer Dealer { get; set; }
    }
}

