namespace Application.DTOs
{
    public class VehicleDto
    {
        public int VehicleId { get; set; }
        public string ModelName { get; set; }
        public string Version { get; set; }
        public int Year { get; set; }
        public string Description { get; set; }
    }

    public class CreateVehicleDto
    {
        public string ModelName { get; set; }
        public string Version { get; set; }
        public int Year { get; set; }
        public string Description { get; set; }
    }

    public class UpdateVehicleDto
    {
        public int VehicleId { get; set; }
        public string ModelName { get; set; }
        public string Version { get; set; }
        public int Year { get; set; }
        public string Description { get; set; }
    }
}

