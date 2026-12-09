using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    public class EmployeeRepository : BaseDAL, IEmployeeRepository
    {
        public EmployeeRepository() : base() { }
        public EmployeeRepository(string connectionString) : base(connectionString) { }

        public async Task<List<Employee>> ListAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<Employee>("SELECT * FROM dbo.Employees ORDER BY EmployeeId DESC;");
            return result.AsList();
        }

        public async Task<Employee?> GetAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Employee>("SELECT * FROM dbo.Employees WHERE EmployeeId = @Id;", new { Id = id });
        }

        public async Task<Employee?> GetByEmailAsync(string email)
        {
            using var conn = GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Employee>("SELECT * FROM dbo.Employees WHERE Email = @Email;", new { Email = email });
        }

        public async Task<int> AddAsync(Employee data)
        {
            const string sql = @"
                INSERT INTO dbo.Employees
                    (FirstName, LastName, DateOfBirth, Email, Phone, Address, Password, IsWorking)
                VALUES
                    (@FirstName, @LastName, @DateOfBirth, @Email, @Phone, @Address, @Password, @IsWorking);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Employee data)
        {
            const string sql = @"
                UPDATE dbo.Employees
                SET FirstName = @FirstName,
                    LastName = @LastName,
                    DateOfBirth = @DateOfBirth,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address,
                    Password = @Password,
                    IsWorking = @IsWorking
                WHERE EmployeeId = @EmployeeId;";

            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.ExecuteAsync("DELETE FROM dbo.Employees WHERE EmployeeId = @Id;", new { Id = id }) > 0;
        }

        public async Task<bool> InUserAsync(int id)
        {
            using var conn = GetConnection();
            var count = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM dbo.Loans WHERE EmployeeId = @Id;", new { Id = id });
            return count > 0;
        }

        public Task<bool> InUseAsync(int id) => InUserAsync(id);

        public async Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId = null)
        {
            const string sql = @"
                SELECT COUNT(1) FROM dbo.Employees
                WHERE Email = @Email AND (@ExcludeId IS NULL OR EmployeeId <> @ExcludeId);";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, new { Email = email, ExcludeId = excludeEmployeeId }) > 0;
        }
    }
}
