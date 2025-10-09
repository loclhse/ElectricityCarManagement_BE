using Application.DTOs;
using Domain.Interfaces;

namespace Application.UseCases.Vehicles
{
    public class GetAllVehiclesUseCase
    {
        private readonly IVehicleRepository _vehicleRepository;

        public GetAllVehiclesUseCase(IVehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }

        public async Task<IEnumerable<VehicleDto>> ExecuteAsync()
        {
            var vehicles = await _vehicleRepository.GetAllAsync();

            return vehicles.Select(v => new VehicleDto
            {
                VehicleId = v.VehicleId,
                ModelName = v.ModelName,
                Version = v.Version,
                Year = v.Year,
                Description = v.Description
            });
        }
    }
}

