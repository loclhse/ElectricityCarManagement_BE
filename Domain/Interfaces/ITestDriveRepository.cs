using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ITestDriveRepository : IGenericRepository<TestDrive>
    {
        Task<IEnumerable<TestDrive>> GetTestDrivesByCustomerIdAsync(int customerId);
        Task<IEnumerable<TestDrive>> GetTestDrivesByDealerIdAsync(int dealerId);
        Task<IEnumerable<TestDrive>> GetTestDrivesByStatusAsync(string status);
    }
}

