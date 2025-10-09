using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class VehicleConfigurationRepository : GenericRepository<VehicleConfiguration>, IVehicleConfigurationRepository
    {
        public VehicleConfigurationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<VehicleConfiguration>> GetConfigurationsByVehicleIdAsync(int vehicleId)
        {
            return await _dbSet
                .Where(vc => vc.VehicleId == vehicleId)
                .Include(vc => vc.Vehicle)
                .ToListAsync();
        }

        public async Task<IEnumerable<VehicleConfiguration>> GetConfigurationsByColorAsync(string color)
        {
            return await _dbSet
                .Where(vc => vc.Color == color)
                .Include(vc => vc.Vehicle)
                .ToListAsync();
        }

        public async Task<IEnumerable<VehicleConfiguration>> GetConfigurationsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _dbSet
                .Where(vc => vc.BasePrice >= minPrice && vc.BasePrice <= maxPrice)
                .Include(vc => vc.Vehicle)
                .ToListAsync();
        }
    }
}

