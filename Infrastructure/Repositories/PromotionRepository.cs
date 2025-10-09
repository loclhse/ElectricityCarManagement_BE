using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PromotionRepository : GenericRepository<Promotion>, IPromotionRepository
    {
        public PromotionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Promotion>> GetActivePromotionsAsync()
        {
            var today = DateTime.Now;
            return await _dbSet
                .Where(p => p.StartDate <= today && p.EndDate >= today)
                .ToListAsync();
        }

        public async Task<IEnumerable<Promotion>> GetPromotionsByConfigIdAsync(int configId)
        {
            return await _dbSet
                .Where(p => p.AppliesToConfigId == configId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Promotion>> GetPromotionsByDealerIdAsync(int dealerId)
        {
            return await _dbSet
                .Where(p => p.AppliesToDealerId == dealerId)
                .ToListAsync();
        }
    }
}

