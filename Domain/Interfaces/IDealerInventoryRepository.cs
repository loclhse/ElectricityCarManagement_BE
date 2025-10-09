using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IDealerInventoryRepository : IGenericRepository<DealerInventory>
    {
        Task<IEnumerable<DealerInventory>> GetInventoryByDealerIdAsync(int dealerId);
        Task<DealerInventory> GetInventoryByDealerAndConfigAsync(int dealerId, int configId);
        Task UpdateInventoryQuantityAsync(int inventoryId, int quantity);
    }
}

