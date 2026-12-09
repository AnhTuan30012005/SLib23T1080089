using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    public class EmployeeService(IEmployeeRepository _employeeRepository) : IEmployeeService
    {
        public async Task<List<Employee>> GetAllEmployeesAsync() => await _employeeRepository.ListAsync() ?? [];

        public async Task<Employee> GetEmployeeByIdAsync(int employeeId)
        {
            if (employeeId <= 0) throw new ArgumentException("Mã nhân viên không hợp lệ.");
            return await _employeeRepository.GetAsync(employeeId)
                ?? throw new KeyNotFoundException($"Không tìm thấy nhân viên mã #{employeeId}.");
        }

        public async Task<int> AddEmployeeAsync(Employee employee)
        {
            ArgumentNullException.ThrowIfNull(employee);
            await ValidateAndNormalizeAsync(employee, null);

            var id = await _employeeRepository.AddAsync(employee);
            if (id <= 0) throw new InvalidOperationException("Thêm mới nhân viên thất bại.");
            employee.EmployeeId = id;
            return id;
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            ArgumentNullException.ThrowIfNull(employee);
            if (employee.EmployeeId <= 0) throw new ArgumentException("Mã nhân viên không hợp lệ.");

            var existing = await _employeeRepository.GetAsync(employee.EmployeeId)
                ?? throw new KeyNotFoundException($"Không tìm thấy nhân viên mã #{employee.EmployeeId}.");

            if (string.IsNullOrWhiteSpace(employee.Password))
                employee.Password = existing.Password;

            await ValidateAndNormalizeAsync(employee, employee.EmployeeId);
            return await _employeeRepository.UpdateAsync(employee);
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            if (employeeId <= 0) throw new ArgumentException("Mã nhân viên không hợp lệ.");
            var existing = await _employeeRepository.GetAsync(employeeId)
                ?? throw new KeyNotFoundException($"Không tìm thấy nhân viên mã #{employeeId}.");

            if (await _employeeRepository.InUseAsync(employeeId))
                throw new InvalidOperationException($"Không thể xóa nhân viên '{existing.FullName}' vì đã từng lập phiếu mượn sách. Hãy chuyển trạng thái sang Đã nghỉ việc.");

            return await _employeeRepository.DeleteAsync(employeeId);
        }

        public async Task<Employee?> AuthorizeAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            var employee = await _employeeRepository.GetByEmailAsync(email.Trim());
            if (employee == null || !employee.IsWorking)
                return null;

            if (string.IsNullOrEmpty(employee.Password) || !string.Equals(employee.Password, password, StringComparison.Ordinal))
                return null;

            return employee;
        }

        public async Task<bool> ChangePasswordAsync(string email, string oldPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Không xác định được tài khoản người dùng.");
            if (string.IsNullOrWhiteSpace(oldPassword))
                throw new ArgumentException("Vui lòng nhập mật khẩu hiện tại.");
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Trim().Length < 4)
                throw new ArgumentException("Mật khẩu mới phải có ít nhất 4 ký tự.");
            if (newPassword.Trim().Length > 50)
                throw new ArgumentException("Mật khẩu mới tối đa 50 ký tự.");

            var employee = await _employeeRepository.GetByEmailAsync(email.Trim())
                ?? throw new KeyNotFoundException("Không tìm thấy tài khoản nhân viên.");

            if (!string.Equals(employee.Password ?? "", oldPassword, StringComparison.Ordinal))
                throw new ArgumentException("Mật khẩu hiện tại không chính xác.");

            employee.Password = newPassword.Trim();
            return await _employeeRepository.UpdateAsync(employee);
        }

        private async Task ValidateAndNormalizeAsync(Employee employee, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(employee.LastName))
                throw new ArgumentException("Họ và tên đệm không được để trống.");
            if (string.IsNullOrWhiteSpace(employee.FirstName))
                throw new ArgumentException("Tên nhân viên không được để trống.");
            if (string.IsNullOrWhiteSpace(employee.Email))
                throw new ArgumentException("Email nhân viên không được để trống.");

            employee.LastName = employee.LastName.Trim();
            employee.FirstName = employee.FirstName.Trim();
            employee.Email = employee.Email.Trim();
            employee.Phone = string.IsNullOrWhiteSpace(employee.Phone) ? null : employee.Phone.Trim();
            employee.Address = string.IsNullOrWhiteSpace(employee.Address) ? null : employee.Address.Trim();
            employee.Password = string.IsNullOrWhiteSpace(employee.Password) ? null : employee.Password.Trim();

            if (employee.LastName.Length > 100) throw new ArgumentException("Họ đệm tối đa 100 ký tự.");
            if (employee.FirstName.Length > 50) throw new ArgumentException("Tên nhân viên tối đa 50 ký tự.");
            if (employee.Email.Length > 50) throw new ArgumentException("Email nhân viên tối đa 50 ký tự.");

            if (await _employeeRepository.EmailExistsAsync(employee.Email, excludeId))
                throw new ArgumentException($"Email '{employee.Email}' đã được dùng cho nhân viên khác.");

            if (employee.DateOfBirth.HasValue && employee.DateOfBirth.Value.Date > DateTime.Today)
                throw new ArgumentException("Ngày sinh không thể lớn hơn ngày hiện tại.");
        }
    }
}
