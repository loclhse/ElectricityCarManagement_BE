using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public int ConfigId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int? PromotionId { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }
        public User User { get; set; }
        public VehicleConfiguration VehicleConfiguration { get; set; }
        public Promotion Promotion { get; set; }
        public SalesContract SalesContract { get; set; }
        public ICollection<Payment> Payments { get; set; }
        public ICollection<Debt> Debts { get; set; }
    }
}

