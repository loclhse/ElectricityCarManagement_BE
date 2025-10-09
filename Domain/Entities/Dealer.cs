using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Dealer
    {
        [Key]
        public int DealerId { get; set; }
        public string DealerName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        // Navigation properties
        public ICollection<User> Users { get; set; }
        public ICollection<Price> Prices { get; set; }
        public ICollection<Promotion> Promotions { get; set; }
        public ICollection<TestDrive> TestDrives { get; set; }
        public ICollection<DealerInventory> DealerInventories { get; set; }
        public ICollection<DealerContract> DealerContracts { get; set; }
        public ICollection<SalesTarget> SalesTargets { get; set; }
        public ICollection<Debt> Debts { get; set; }
    }
}

