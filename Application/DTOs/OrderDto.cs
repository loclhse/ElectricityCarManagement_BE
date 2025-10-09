namespace Application.DTOs
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int UserId { get; set; }
        public int ConfigId { get; set; }
        public string VehicleModel { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int? PromotionId { get; set; }
    }

    public class CreateOrderDto
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public int ConfigId { get; set; }
        public decimal TotalAmount { get; set; }
        public int? PromotionId { get; set; }
    }

    public class UpdateOrderStatusDto
    {
        public int OrderId { get; set; }
        public string Status { get; set; }
    }
}

