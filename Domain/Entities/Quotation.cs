using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Quotation
    {
        [Key]
        public int QuotationId { get; set; }
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public int ConfigId { get; set; }
        public decimal QuotedPrice { get; set; }
        public DateTime QuotationDate { get; set; }
        public string Status { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }
        public User User { get; set; }
        public VehicleConfiguration VehicleConfiguration { get; set; }
    }
}

