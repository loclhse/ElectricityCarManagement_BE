using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IQuotationRepository : IGenericRepository<Quotation>
    {
        Task<IEnumerable<Quotation>> GetQuotationsByCustomerIdAsync(int customerId);
        Task<IEnumerable<Quotation>> GetQuotationsByStatusAsync(string status);
        Task<IEnumerable<Quotation>> GetQuotationsByUserIdAsync(int userId);
    }
}

