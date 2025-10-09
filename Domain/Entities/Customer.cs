namespace Domain.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime? DateOfBirth { get; set; }

        // Navigation properties
        public ICollection<Quotation> Quotations { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<TestDrive> TestDrives { get; set; }
        public ICollection<FeedbackComplaint> FeedbackComplaints { get; set; }
        public ICollection<Debt> Debts { get; set; }
    }
}

