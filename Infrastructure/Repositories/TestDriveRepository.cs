using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TestDriveRepository : GenericRepository<TestDrive>, ITestDriveRepository
    {
        public TestDriveRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<TestDrive>> GetTestDrivesByCustomerIdAsync(int customerId)
        {
            return await _dbSet
                .Where(td => td.CustomerId == customerId)
                .Include(td => td.Customer)
                .ToListAsync();
        }

        public async Task<IEnumerable<TestDrive>> GetTestDrivesByDealerIdAsync(int dealerId)
        {
            return await _dbSet
                .Where(td => td.DealerId == dealerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TestDrive>> GetTestDrivesByStatusAsync(string status)
        {
            return await _dbSet
                .Where(td => td.Status == status)
                .ToListAsync();
        }
    }
}

