using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class SalesReport
    {
        [Key]
        public int ReportId { get; set; }
        public string ReportName { get; set; }
        public DateTime ReportDate { get; set; }
        public int GeneratedByUserId { get; set; }
        public string DataJson { get; set; }

        // Navigation properties
        public User GeneratedByUser { get; set; }
    }
}

