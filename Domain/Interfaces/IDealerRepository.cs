using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IDealerRepository : IGenericRepository<Dealer>
    {
        Task<Dealer> GetByNameAsync(string dealerName);
        Task<IEnumerable<Dealer>> GetDealersByRegionAsync(string region);
    }
}

