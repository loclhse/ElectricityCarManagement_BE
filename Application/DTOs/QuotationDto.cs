namespace Application.DTOs
{
    public class QuotationDto
    {
        public int QuotationId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int UserId { get; set; }
        public int ConfigId { get; set; }
        public decimal QuotedPrice { get; set; }
        public DateTime QuotationDate { get; set; }
        public string Status { get; set; }
    }

    public class CreateQuotationDto
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public int ConfigId { get; set; }
        public decimal QuotedPrice { get; set; }
    }
}

