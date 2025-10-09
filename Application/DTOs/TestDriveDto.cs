namespace Application.DTOs
{
    public class TestDriveDto
    {
        public int TestDriveId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int ConfigId { get; set; }
        public int DealerId { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }

    public class CreateTestDriveDto
    {
        public int CustomerId { get; set; }
        public int ConfigId { get; set; }
        public int DealerId { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string Notes { get; set; }
    }

    public class UpdateTestDriveStatusDto
    {
        public int TestDriveId { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }
}

