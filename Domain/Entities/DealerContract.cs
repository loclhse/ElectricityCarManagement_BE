using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class DealerContract
    {
        [Key]
        public int DealerContractId { get; set; }
        public int DealerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Terms { get; set; }
        public string Status { get; set; }

        // Navigation properties
        public Dealer Dealer { get; set; }
    }
}

