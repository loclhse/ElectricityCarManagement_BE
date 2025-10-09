using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IVehicleRepository : IGenericRepository<Vehicle>
    {
        Task<IEnumerable<Vehicle>> GetVehiclesByYearAsync(int year);
        Task<IEnumerable<Vehicle>> GetVehiclesByModelAsync(string modelName);
    }
}

