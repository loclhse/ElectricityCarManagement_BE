using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class FeedbackComplaint
    {
        [Key]
        public int FeedbackId { get; set; }
        public int CustomerId { get; set; }
        public int? UserId { get; set; }
        public string Type { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string Status { get; set; }
        public string ResolutionNotes { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }
        public User User { get; set; }
    }
}

