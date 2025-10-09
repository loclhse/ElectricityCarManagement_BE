using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DealerRepository : GenericRepository<Dealer>, IDealerRepository
    {
        public DealerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Dealer> GetByNameAsync(string dealerName)
        {
            return await _dbSet.FirstOrDefaultAsync(d => d.DealerName == dealerName);
        }

        public async Task<IEnumerable<Dealer>> GetDealersByRegionAsync(string region)
        {
            return await _dbSet.Where(d => d.Address.Contains(region)).ToListAsync();
        }
    }
}

