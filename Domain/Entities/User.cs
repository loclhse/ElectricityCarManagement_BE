using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; }
        public int? DealerId { get; set; }

        
        /*
        public Dealer Dealer { get; set; }
        public ICollection<Quotation> Quotations { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<FeedbackComplaint> FeedbackComplaints { get; set; }
        public ICollection<SalesReport> SalesReports { get; set; }
        */
    }
}

