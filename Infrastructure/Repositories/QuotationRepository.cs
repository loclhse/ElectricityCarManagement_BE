using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class QuotationRepository : GenericRepository<Quotation>, IQuotationRepository
    {
        public QuotationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Quotation>> GetQuotationsByCustomerIdAsync(int customerId)
        {
            return await _dbSet
                .Where(q => q.CustomerId == customerId)
                .Include(q => q.Customer)
                .ToListAsync();
        }

        public async Task<IEnumerable<Quotation>> GetQuotationsByStatusAsync(string status)
        {
            return await _dbSet.Where(q => q.Status == status).ToListAsync();
        }

        public async Task<IEnumerable<Quotation>> GetQuotationsByUserIdAsync(int userId)
        {
            return await _dbSet.Where(q => q.UserId == userId).ToListAsync();
        }
    }
}

