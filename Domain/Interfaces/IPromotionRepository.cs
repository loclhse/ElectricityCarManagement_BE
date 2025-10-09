using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IPromotionRepository : IGenericRepository<Promotion>
    {
        Task<IEnumerable<Promotion>> GetActivePromotionsAsync();
        Task<IEnumerable<Promotion>> GetPromotionsByConfigIdAsync(int configId);
        Task<IEnumerable<Promotion>> GetPromotionsByDealerIdAsync(int dealerId);
    }
}

