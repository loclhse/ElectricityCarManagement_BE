using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class VehicleRepository : GenericRepository<Vehicle>, IVehicleRepository
    {
        public VehicleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Vehicle>> GetVehiclesByYearAsync(int year)
        {
            return await _dbSet
                .Where(v => v.Year == year)
                .ToListAsync();
        }

        public async Task<IEnumerable<Vehicle>> GetVehiclesByModelAsync(string modelName)
        {
            return await _dbSet
                .Where(v => v.ModelName.Contains(modelName))
                .ToListAsync();
        }
    }
}

