using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    public interface IEmployeeRepository : ICommonRepository<Employee>
    {
        Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId = null);
        Task<Employee?> GetByEmailAsync(string email);
    }
}
