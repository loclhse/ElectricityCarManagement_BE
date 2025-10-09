using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DealerInventoryRepository : GenericRepository<DealerInventory>, IDealerInventoryRepository
    {
        public DealerInventoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<DealerInventory>> GetInventoryByDealerIdAsync(int dealerId)
        {
            return await _dbSet
                .Where(di => di.DealerId == dealerId)
                .Include(di => di.VehicleConfiguration)
                .ToListAsync();
        }

        public async Task<DealerInventory> GetInventoryByDealerAndConfigAsync(int dealerId, int configId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(di => di.DealerId == dealerId && di.ConfigId == configId);
        }

        public async Task UpdateInventoryQuantityAsync(int inventoryId, int quantity)
        {
            var inventory = await GetByIdAsync(inventoryId);
            if (inventory != null)
            {
                inventory.Quantity = quantity;
                inventory.LastUpdated = DateTime.Now;
                await UpdateAsync(inventory);
            }
        }
    }
}

