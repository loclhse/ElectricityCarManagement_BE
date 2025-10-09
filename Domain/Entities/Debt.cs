using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Debt
    {
        [Key]
        public int DebtId { get; set; }
        public int CustomerId { get; set; }
        public int DealerId { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public string DebtType { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }
        public Dealer Dealer { get; set; }
        public Order Order { get; set; }
    }
}

