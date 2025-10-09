using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IVehicleConfigurationRepository : IGenericRepository<VehicleConfiguration>
    {
        Task<IEnumerable<VehicleConfiguration>> GetConfigurationsByVehicleIdAsync(int vehicleId);
        Task<IEnumerable<VehicleConfiguration>> GetConfigurationsByColorAsync(string color);
        Task<IEnumerable<VehicleConfiguration>> GetConfigurationsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    }
}

