using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class TestDrive
    {
        [Key]
        public int TestDriveId { get; set; }
        public int CustomerId { get; set; }
        public int ConfigId { get; set; }
        public int DealerId { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }
        public VehicleConfiguration VehicleConfiguration { get; set; }
        public Dealer Dealer { get; set; }
    }
}

