using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class SalesContract
    {
        [Key]
        public int ContractId { get; set; }
        public int OrderId { get; set; }
        public DateTime ContractDate { get; set; }
        public string PaymentTerms { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Status { get; set; }

        // Navigation properties
        public Order Order { get; set; }
    }
}

