using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByOrderIdAsync(int orderId)
        {
            return await _dbSet
                .Where(p => p.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalPaymentsByOrderIdAsync(int orderId)
        {
            return await _dbSet
                .Where(p => p.OrderId == orderId)
                .SumAsync(p => p.Amount);
        }
    }
}

