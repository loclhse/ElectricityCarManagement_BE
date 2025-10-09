using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetPaymentsByOrderIdAsync(int orderId);
        Task<decimal> GetTotalPaymentsByOrderIdAsync(int orderId);
    }
}

