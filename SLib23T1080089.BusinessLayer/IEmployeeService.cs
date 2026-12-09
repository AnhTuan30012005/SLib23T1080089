using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<Employee> GetEmployeeByIdAsync(int employeeId);
        Task<int> AddEmployeeAsync(Employee employee);
        Task<bool> UpdateEmployeeAsync(Employee employee);
        Task<bool> DeleteEmployeeAsync(int employeeId);
        Task<Employee?> AuthorizeAsync(string email, string password);
        Task<bool> ChangePasswordAsync(string email, string oldPassword, string newPassword);
    }
}
