using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<Customer> GetByEmailAsync(string email);
        Task<Customer> GetByPhoneNumberAsync(string phoneNumber);
        Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm);
    }
}

